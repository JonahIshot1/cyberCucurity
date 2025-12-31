using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace BaseConverter
{
    internal class Jonah
    {
        static long gcd (long in1, long in2)
        {
            while(in2!= 0)
            {
                long t = in2;
                in2 = in1 % in2;
                in1 = t;
            }
            return in1;
        }
        static bool isCoPrimne(int in1 ,int in2)
        {
            return gcd(in1, in2) == 1;
        }

        static string baseConverter(int inP,int b2)
        {
            Stack<int> powersB = new();
            powersB.Push(1);
            int count=1;
            while (true)
            {
                if (Math.Pow(b2, count) > inP) break;
                powersB.Push((int)Math.Pow(b2, count));
                count++;
            }
            Queue<int> stuf =new();
            //int num1 = inP / b2;
            //stuf.Push(num1);
            count = powersB.Count() ;
            for (int i =0; i<count;i++)
            {
                int div = powersB.Pop();
                stuf.Enqueue(inP / div);
                inP = inP % div;
            }
            StringBuilder sb = new();
            for(int i =0; i < count;i++)
            {
                sb.Append((char)(stuf.Dequeue()+'A'));
            }
            return sb.ToString();
            
        }
        static void Main(string[] args)
        {
            //Console.WriteLine("what two numbers do you want to find the gcd of");
            //Console.Write("num1: ");
            //long num1 = long.Parse( Console.ReadLine());
            //Console.Write("num2: ");
            //long num2 = long.Parse(Console.ReadLine());
            //Console.Write("the gcd is: ");
            //Console.Write(gcd(num1, num2));

            string convert = baseConverter(1312909,64);

            
           
        }
    }
}
