
using System.Text;
namespace Entropy
{
    internal class Program
    {
        static string compress(string inP)
        {
            StringBuilder outP =new StringBuilder();
            char previous =inP[0];
            int streak=0;
            for(int i = 0;i < inP.Length;i++)
            {
                if (inP[i].CompareTo(previous)==0)
                {
                    streak++;
                    previous = inP[i];
                    continue;
                }
                outP.Append(previous);
                outP.Append(streak);
                previous = inP[i];
                streak = 1;
            }
            outP.Append(inP[inP.Length-1]);
            outP.Append(streak);
            return outP.ToString();
        }
        static string uncompress(string inP)
        {
            StringBuilder outP = new StringBuilder();
            for (int i =0; i < inP.Length;i+=2)
            {
                if(i%2==0)
                {
                    for (int l =0; l < (int)inP[i+1]-48;l++)
                    { 
                        outP.Append(inP[i]);
                    }
                }
            }
            return outP.ToString();
        }
        static int[] compressV2(string inPut)
        {
            string[] 
        }
        static void Main(string[] args)
        {
            Console.WriteLine("What do u wana compress");
            string imput = Console.ReadLine();
            Console.WriteLine(compress(imput));
            Console.WriteLine(uncompress(compress(imput)));
        }
    }
}
