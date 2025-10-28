using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TCP_CHAT
{
    public class Server
    {
        private TcpListener tcpListener;
        private int port;

        public Server(int port)
        {
            this.port = port;
        }

        public async Task ServerStart()
        {
            tcpListener = new TcpListener(System.Net.IPAddress.Any, port);
            tcpListener.Start();
            Console.WriteLine("Server has started to listen client requests");
            while (true)
            {
                var client = await tcpListener.AcceptTcpClientAsync();
                _ = HandleClient(client);
            }
        }

        private static async Task HandleClient(TcpClient client)
        {
            Console.WriteLine("Client has connected to the server");
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
            using var writer = new StreamWriter(stream, Encoding.UTF8, bufferSize: 1024, leaveOpen: true) { AutoFlush = true };
            while (true)
            {
                Console.WriteLine("Check");
                string? line = await reader.ReadLineAsync();

                if (line == null)
                {
                    Console.WriteLine("Client has disconnected");
                    break;
                }
                Console.WriteLine($"recieved: {line}");
                await writer.WriteLineAsync("Echo: " + line);
                //byte[] buffer = new byte[1024];

                //int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                //if (bytesRead == 0) break;

                //string message = Encoding.UTF8.GetString(buffer);
                //Console.WriteLine($"recieved: {message}");
                //var response = Encoding.UTF8.GetBytes("Echo: " + message);
                //await stream.WriteAsync(response, 0, response.Length);
            }
            client.Close();
            Console.WriteLine("Client has disconnected");
        }
    }
}
