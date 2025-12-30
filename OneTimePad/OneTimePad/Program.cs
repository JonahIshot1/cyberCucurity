using System.Net.Http.Headers;
using System.Text;

namespace OneTimePad
{
    internal class Program
    {
        static string makeKey(string input)
        {
            Random rand = new Random();
            StringBuilder outP = new StringBuilder();
            for(int i =0; i < input.Length; i++)
            {
                if ((int)input[i]-65<0|| (int)input[i] - 65 > 26)
                {
                    outP.Append(input[i]);
                    continue;
                }
                outP.Append((char)(rand.Next(0,26)+65));
            }
            return outP.ToString();
        }
        static byte[] encrypt(string inPut, string key)
        {
            byte[] outP = new byte[inPut.Length];

            for(int i =0; i < inPut.Length;i++)
            {
                outP[i] = (byte)((int)inPut[i] ^ (int)key[i]);
            }
            return outP;

        }
        static byte[] unEncrypt(byte[] inPut, string key)
        {
            byte[] outP = new byte[inPut.Length];

            for (int i = 0; i < inPut.Length; i++)
            {
                outP[i] = (byte)((int)inPut[i] ^ (int)key[i]);
            }
            return outP;

        }
        static void Main(string[] args)
        {

            Console.WriteLine("what the input");
            string input = Console.ReadLine().ToUpper();
            Console.Write("your key is: ");
            string key = makeKey(input);
            Console.WriteLine(key);
            Console.Write("encrypted version is: ");
            byte[] encrypted = encrypt(input, key);
            for(int i =0; i < encrypted.Length;i++)
            {
                Console.Write(encrypted[i]);
                Console.Write(',');
            }
            byte[] encrypted2 = unEncrypt(encrypted, key);
            Console.WriteLine("unencrypted version: ");
            for (int i = 0; i < encrypted.Length; i++)
            {
                Console.Write((char)encrypted2[i]);

            }
        }
    }
}
