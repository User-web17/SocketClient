using System.Linq.Expressions;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            // 1. Create
            using Socket server = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);

            // 2. Bind
            server.Bind(new IPEndPoint(IPAddress.Any, 9090));

            // 3. Listen
            server.Listen();

            Console.WriteLine("Server started...");

            // 4. Accept Async
            while (true)
            {
                Socket client = await server.AcceptAsync();
                Console.WriteLine($"New client: {client.RemoteEndPoint}");

                _ = Task.Run(async () =>
                {
                    try
                    {
                        byte[] buffer = new byte[1024];

                        while (true)
                        {
                            int bytesRead = await client.ReceiveAsync(buffer);

                            if (bytesRead == 0)
                                break;

                            string text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            Console.WriteLine($"Client: {text}");

                            string response = $"Echo: {text}\n";
                            byte[] data = Encoding.UTF8.GetBytes(response);

                            await client.SendAsync(data);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    finally
                    {
                        if (client.Connected)
                            client.Shutdown(SocketShutdown.Both);
                        client.Close();
                        Console.WriteLine("Client disconnected");
                    }
                });
            }
        }
    }
}
