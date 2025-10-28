using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    public class ClientTCP
    {
        private string host; 
        private int port;
        public ClientTCP(string host, int port) 
        {
            this.host = host;
            this.port = port;
        }

        public async Task ClientStart()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();


            using (var client = new TcpClient())
            {
                await client.ConnectAsync(this.host, this.port);
                using (var clientStream = client.GetStream())
                {
                    while (true)
                    {
                        Console.WriteLine("> ");
                        string message = Console.ReadLine();

                        if (message == null) break;

                        string fullMessage = $"{name}> {message}";

                        var send = Encoding.UTF8.GetBytes(fullMessage);
                        await clientStream.WriteAsync(send, 0, send.Length);
                        var buffer = new byte[1024];

                        int bytesRead = await clientStream.ReadAsync(buffer, 0, buffer.Length);
                        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine(response);
                    }
                }
            }
        }
    }
}
