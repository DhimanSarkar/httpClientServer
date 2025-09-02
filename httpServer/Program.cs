using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Specialized;

namespace httpServer
{
    class Program
    {
        public static async Task<int> Main()
        {
            System.Console.WriteLine("httpServer");

            await RunServer(80);

            return 0;
        }

        public static async Task<int> RunServer(int port)
        {
            HttpListener listener = new();

            String prefix = $"http://*:{port}/";

            listener.Prefixes.Add(prefix);
            listener.Start();
            Console.WriteLine($"Listening at port {port}");

            while (true)
            {
                HttpListenerContext context = await listener.GetContextAsync();
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;
                NameValueCollection query = request.QueryString;
                DateTime now = DateTime.Now;
                String timeStamp = now.ToString();

                Console.WriteLine($"{timeStamp} \t Client Connected from {request.RemoteEndPoint} \t Requested URL: {request.Url}");

                response.AddHeader("Content-Type", "application/json");

                Stream output = response.OutputStream;

                string responseString = $"{{\"Timestamp\":\"{timeStamp}\",\"Client IP\":\"{request.RemoteEndPoint}\",\"URL\":\"{request.Url}\"}}";

                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                output.Write(buffer, 0, buffer.Length);

                output.Close();
            }
            listener.Close();   
            return 0;
        }
    }
}

