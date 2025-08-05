using System;

namespace ApiHelper
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            ApiResponse response = ApiHelper.Get("http://localhost:8080/test");
            Console.WriteLine(response.ToString());
        }
    }
}