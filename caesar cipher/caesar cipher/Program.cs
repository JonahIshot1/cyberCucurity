using System.Data;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace caesar_cipher
{
    internal class Program
    {
        static string Encrypt(int key, string inPut)
        {
            StringBuilder outP = new StringBuilder();
            for (int i = 0; i < inPut.Length; i++)
            {
                if ((int)inPut[i] - 65 < 0 || (int)inPut[i] - 65 > 25)
                {
                    outP.Append(inPut[i]);
                    continue;
                }
                int val = ((int)inPut[i] + key) - 65;
                char addLetter = (char)((val % 26) + 65);
                outP.Append(addLetter);
            }
            return outP.ToString();

        }
        static void CrackVol2(string inP)
        {
            char[] common = { 'Z', 'X', 'K', 'Y', 'W', 'Q' };
            string[] EncryptedTest = new string[26];
            for (int i = 0; i < EncryptedTest.Length; i++)
            {
                EncryptedTest[i] = Encrypt(i, inP);
                //-----------test the encrypted------------//
                bool wordLost = false;
                int freqent = 0;
                for (int p = 0; p < EncryptedTest[i].Length; p++)
                {
                    for (int l = 0; l < common.Length; l++)
                    {
                        if (EncryptedTest[i][p].CompareTo(common[l]) == 0)
                        {
                            freqent++;
                        }
                    }
                    if (freqent >= EncryptedTest[i].Length / 10)
                    {
                        wordLost = true;
                    }

                }
                if (!wordLost)
                {
                    Console.WriteLine(EncryptedTest[i]);
                    return;
                }
            }
        }
        static void Crack(string inP, string[] words)
        {
            int[] likely = new int[26];
            string[] EncryptedTest = new string[26];
            for (int i = 0; i < likely.Length; i++)
            {
                EncryptedTest[i] = Encrypt(i, inP);
            }

            for (int i = 0; i < likely.Length; i++)
            {
                string[] wordBreak = EncryptedTest[i].Split(' ');
                if (wordBreak.Length > 100)
                {
                    Random rand = new Random();
                    for (int l = 0; l < Math.Log(wordBreak.Length, 1.5); l++)
                    {
                        for (int o = 0; o < words.Length; o++)
                        {
                            int randomIndex = rand.Next(0, wordBreak.Length);

                            if (words[o].CompareTo(wordBreak[randomIndex].ToLower()) == 0)
                            {
                                likely[i]++;
                                Console.WriteLine("booom chika boom");
                            }
                        }
                    }
                }

                else
                {
                    Random rand = new Random();
                    for (int l = 0; l < wordBreak[l].Length; l++)
                    {
                        for (int o = 0; o < words.Length; o++)
                        {
                            if (words[o].CompareTo(wordBreak[l].ToLower()) == 0)
                            {
                                likely[i]++;
                                Console.WriteLine("booom chika boom");
                            }
                        }
                    }
                }

            }

            int biggest = 0;
            int biggestPos = 0;
            for (int i = 0; i < likely.Length; i++)
            {
                if (biggest < likely[i])
                {
                    biggest = likely[i];
                    biggestPos = i;
                }
            }
            Console.WriteLine("clossest word");
            Console.WriteLine(Encrypt(biggestPos, inP));
            Console.Write("key: ");
            Console.WriteLine((26 - biggestPos) % 26);
        }
        // my name is brandune and i like to eat apples on mars with my alien freinds because they are supper cool


        static void Main(string[] args)
        {
            double[] letterFrequencies = {
            8.167,  // A
            1.492,  // B
            2.782,  // C
            4.253,  // D
            12.702, // E
            2.228,  // F
            2.015,  // G
            6.094,  // H
            6.966,  // I
            0.153,  // J
            0.772,  // K
            4.025,  // L
            2.406,  // M
            6.749,  // N
            7.507,  // O
            1.929,  // P
            0.095,  // Q
            5.987,  // R
            6.327,  // S
            9.056,  // T
            2.758,  // U
            0.978,  // V
            2.360,  // W
            0.150,  // X
            1.974,  // Y
            0.074   // Z
};


            //StringBuilder pout = new StringBuilder();
            //string input;
            //Console.WriteLine("what do u wana encryot");
            //input = Console.ReadLine();
            string input = File.ReadAllText("\\\\GMRDC1\\Folder Redirection\\Jonah.Plishner\\Documents\\GitHub\\cyber security\\caesar cipher\\caesar cipher\\TestBook.txt");
            Console.WriteLine("whats ur key");
            int key = Console.Read() - 48;
            input = input.ToUpper();
            Console.WriteLine("all done");
            string finished = Encrypt(key, input);
            Console.WriteLine(finished);

            // Console.WriteLine("what do u wana decript");
            // string input2 = Console.ReadLine();

            string[] words = File.ReadAllLines("\\\\GMRDC1\\Folder Redirection\\Jonah.Plishner\\Documents\\GitHub\\cyber security\\caesar cipher\\caesar cipher\\words.txt");
            Stopwatch stopwatch = Stopwatch.StartNew();
            Crack(finished,words);
            Console.WriteLine("Time elapsed: " + stopwatch.Elapsed);
            // CrackVol2(input2);
        }
    }
}
