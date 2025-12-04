using System;
using System.Net.Sockets;
using System.Text;

namespace TcpClientApp
{
    internal class Program
    {
        private const string ServerIp = "127.0.0.1";
        private const int Port = 7777;

        static void Main()
        {
            try
            {
                using TcpClient client = new();
                Console.WriteLine($"Подключение к серверу {ServerIp}:{Port}");
                client.Connect(ServerIp, Port);
                Console.WriteLine("Подключено! Введите текст (или /quit для выхода)\n");

                using NetworkStream stream = client.GetStream();

                while (true)
                {
                    string? input = Console.ReadLine();
                    
                    if (input == null || input.Trim() == "/quit")
                    {
                        Console.WriteLine("Пока!");
                        break;
                    }
                    
                    if (string.IsNullOrWhiteSpace(input))
                        continue;

                    string message = input + "\r\n";
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    stream.Write(data, 0, data.Length);
                    
                    byte[] buffer = new byte[256];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                    Console.WriteLine($"Сервер: длина = {response}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка соединения: {ex.Message}");
            }
        }
    }
}