using System.Net;
using System.Net.Sockets;

namespace ServerForDebugSnake
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
            TcpListener tcpListener = new TcpListener(IPAddress.Any, 999);
            tcpListener.Start();
            List<Thread> threads = new List<Thread>();
            Console.WriteLine("Wait for client");
            while (true)
            {
               var client = tcpListener.AcceptTcpClient();
               var stream = client.GetStream();
                Thread thread = new Thread(Read);
                thread.Start(stream);
                threads.Add(thread);
                Console.WriteLine("client Accepted!");
            }

        }
        private static void Read(object obj)
        {
            using (var stream = (Stream)obj)
            {
                try
                {
                    var read = new StreamReader(stream);
                    while (true)
                    {

                        string? line = read.ReadLine();

                        Console.WriteLine(line);
                        if (line == "end" || line == null)
                        {
                            Console.WriteLine("end");
                            break;
                        }
                    }

                }
                catch (Exception)
                {
                    stream.Dispose();
                }
            }
        }
               
    }
}
