using System.Buffers;
using System.Data.Common;
using System.Diagnostics;
using System.Security.Cryptography;

namespace primeFInder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int max = 1000000000;
            bool[] isPrime = new bool[max+1];
            Console.WriteLine("start");
            for(int i =2; i < isPrime.Length;i++)
            {
                isPrime[i] = true;
            }
            var sw = Stopwatch.StartNew();
            for(int i =2; i*i <= max;i++)
            {
                if (!isPrime[i]) continue;
                for (int j =i*i; j <=max; j+=i)
                {
                    isPrime[j] = false;
                }
            }
            sw.Stop();
            
            for(int i =0; i < isPrime.Length;i++)
            {
                if (isPrime[i]== true)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
