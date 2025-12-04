using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.IO;
using System.Text;
namespace TcpServerApp;

internal class Program
{
    private const int Port = 7777;
    private static readonly IPAddress IPAddress = IPAddress.Any;  

    static void Main(string[] args)
    {
        TcpListener listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();
        Console.WriteLine($"Сервер запущен на {IPAddress}:{Port}");
        Console.WriteLine("Жду умных людей");
        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("Клиент подключен");
            _ = System.Threading.Tasks.Task.Run(() => HandleClient(client));

        }
    }

    private static void HandleClient(TcpClient client)
    {
        Console.WriteLine($"Клиент подключён: {client.Client.RemoteEndPoint}");

        try
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                var buffer = new byte[4096];

                while (true)
                {
                    var sb = new StringBuilder();
                    
                    int bytesRead;
                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                        if (sb.ToString().Contains('\n'))
                            break;
                    }

                    if (bytesRead == 0) 
                    {
                        Console.WriteLine("Клиент отключился (соединение закрыто с его стороны)");
                        return;
                    }

                    string received = sb.ToString().TrimEnd('\r', '\n');

                    if (received.Equals("/quit", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Клиент завершил сессию командой /quit");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(received))
                        continue;

                    Console.WriteLine($"Получено: {received} , (длина: {received.Length})");

                    string response = received.Length + "\r\n";
                    byte[] data = Encoding.UTF8.GetBytes(response);
                    stream.Write(data, 0, data.Length);
                }
            }
        }
        catch (IOException)
        {
            Console.WriteLine("Клиент отключился (разрыв соединения)");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка обработки клиента: {e.Message}");
        }
    }
}