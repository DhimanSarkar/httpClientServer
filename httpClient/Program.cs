using System;
using System.Net.Http;

namespace httpClient
{
    class Program
    {        
        public static async Task<int> Main()
        {
            Console.WriteLine("httpClient");

            HttpClient client = new();

            await GetSensorAsync(client);
                       
            return 0;
        }
        static async Task<int> GetSensorAsync(HttpClient client)
        {
            var response = await client.GetStringAsync("http://1.1.1.1:80/");

            Console.Write(response.ToString());

            return 0;
        }
    }
}

