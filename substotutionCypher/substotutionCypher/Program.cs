using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace substotutionCypher
{
    internal class Program
    {
        static bool IsValidkey(string key)
        {
            StringBuilder sb = new StringBuilder();         
            for (int i = 0; i < key.Length; i++)
            {
                for(int l =0;l<sb.Length;l++)
                {
                    if (key[i] == sb.ToString()[l])
                    {
                        return false;
                    }
                }
                sb.Append(key[i]);
            }
            return true; 
        }
        static string NewAlphabet(string alphabet, string key)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder alphabetSb = new StringBuilder();
            alphabetSb.Append(alphabet);
            sb.Append(key);
            for (int i = 0; i < alphabet.Length; i++)
            {
                for (int l = 0; l < key.Length; l++)
                {
                    if (alphabet[i] == key[l])
                    {
                        alphabetSb.Replace(key[l], ' ');
                        break;
                    }
                }
            }
            sb.Append(ShuffleString(alphabetSb.ToString().Replace(" ", ""), key));
            return sb.ToString();
        }
        static string ShuffleString(string inP, string key)
        {
            StringBuilder sb = new StringBuilder();
            Random randy = new Random(Hash(key));
            for(int i =0; i < inP.Length;i++) {sb.Insert(randy.Next(0,i), inP[i]);}
            return sb.ToString();
        }
        static int Hash(string key)
        {
            long val = key[0];
            for(int i =1; i < key.Length;i++)
            {
                val *= key[i];
            }

            return (int)(((val % 10061) * (val % 10061))) ;

        }
        static string encrypt(string alphabet, string iN)
        {
            string inP = iN.ToUpper();
            int[] asciiVals = new int[inP.Length];
            for(int i =0; i < inP.Length;i++)
            {
                asciiVals[i] = ((int)inP[i])-65;
            }
            StringBuilder sb = new StringBuilder();
            for(int i =0; i < inP.Length;i++)
            {
                if(asciiVals[i]<0|| asciiVals[i]>26)
                {
                    sb.Append((char)(asciiVals[i]+65));
                    continue;
                }
                sb.Append(alphabet[asciiVals[i]]);
            }
            return sb.ToString();
        }
        static string decrypt(string alphabet, string iN)
        {
            string inP = iN.ToUpper();
            int[] asciiVals = new int[inP.Length];
            for (int i = 0; i < inP.Length; i++)
            {
                asciiVals[i] = ((int)inP[i]) - 65;
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < inP.Length; i++)
            {
                if (asciiVals[i] < 0 || asciiVals[i] > 26)
                {
                    sb.Append((char)(asciiVals[i] + 65));
                    continue;
                }
                sb.Append(alphabet[asciiVals[i]]);
            }
            return sb.ToString();
        }

        static void Main(string[] args)
        {
            var s = new Stopwatch();
            s.Start();
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string key="ll";
            while(!IsValidkey(key))
            {
                Console.Write("whats ur key: ");
                key = Console.ReadLine();
            }
            string newAlphabet = NewAlphabet(alphabet, key);
            Console.Write("new Alphabet:");
            Console.WriteLine(newAlphabet);
            s.Stop();
            Console.Write("seed: ");
            Console.WriteLine(Hash(key));
            Console.Write("what do you want to encrypt: ");
            string inP = Console.ReadLine();
            Console.Write("encrypted message: ");
            string encrypted = encrypt(newAlphabet, inP);
            Console.WriteLine(encrypted);
            Console.Write("decrypted message: ");
            Console.WriteLine(decrypt(alphabet,encrypted));


        }
    }
}
