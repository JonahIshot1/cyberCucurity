using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Xml.Serialization;

namespace transpoSitionEncryption
{
    public partial class Form1 : Form
    {
        string Pretzle = char.ConvertFromUtf32(0x1F968);
        static string[] SplitByLength(string input, int sectionLength)
        {
            int count = (input.Length + sectionLength - 1) / sectionLength;
            string[] result = new string[count];

            for (int i = 0; i < count; i++)
            {
                int start = i * sectionLength;
                int length = Math.Min(sectionLength, input.Length - start);
                result[i] = input.Substring(start, length);
            }

            // Pad the last section if needed
            int lastIndex = result.Length - 1;
            int paddingNeeded = sectionLength - result[lastIndex].Length;

            if (paddingNeeded > 0)
            {
                result[lastIndex] = result[lastIndex] + new string('*', paddingNeeded);
            }

            return result;
        }
        async void makeKeyAnimation(KeyChar[] ke, string[] inputs, string og)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < ke.Length; i++)
            {
                sb.Append(ke[i].Key);
            }
            //string key = sb.ToString();
            string key = og;
            Point[] positions = new Point[ke.Length];

            for (int i = 0; i < ke.Length; i++)
            {
                int x = 470 + (35 * i);
                int y = 160;

                // Create button on the form itself
                Button button = new Button();
                button.Location = new Point(x, y);
                button.Size = new Size(30, 30);
                button.Text = og[i].ToString();
                this.Controls.Add(button); // 'this' is the current Form

                // Store the position
                positions[i] = new Point(x, y);
            }
            for (int i = 0; i < key.Length; i++)
            {
                int j = ke[i].Pos;
                for (int l = 0; l < inputs.Length; l++)
                {
                    Button button = new Button();
                    button.Location = new Point(positions[j].X, positions[j].Y + 50 + 35 * l);
                    button.Size = new Size(30, 30);
                    button.Text = inputs[l][j].ToString();
                    this.Controls.Add(button);
                    await Task.Delay(250); // pause properly
                }
            }

        }

        //LBHNWS


        //hello my name is jonah and i like to eat bannas
        public string Encrypt(string input, string ke)
        {
            Key key = new Key(ke);
            StringBuilder sb = new StringBuilder();
            string[] splitText = SplitByLength(input, key.length);
            makeKeyAnimation(key.NewKey, splitText, ke);
            for (int l = 0; l < splitText[0].Length; l++)
            {
                int j = key.NewKey[l].Pos;
                for (int i = 0; i < splitText.Length; i++)
                {
                    if (splitText[i][j] != '*') { sb.Append(splitText[i][j]); }

                }
            }

            return sb.ToString();
        }
        public string Decrypt(string k,string inP)
        {
            Key key = new Key(k);
            char[][] outP = new char[key.length][];
            for (int i = 0; i < outP.Length; i++)
            {
                outP[i] = new char[(int)Math.Ceiling((double)inP.Length / key.length)];
            }
            for (int l = 0; l < outP[0].Length; l++)
            {
                for (int i = 0; i < outP.Length; i++)
                {
/*                    outP[i][l] = '';*/
                }
            }
            int blankAmnt = key.length- inP.Length % key.length;
            for (int i = key.length - blankAmnt; i < key.length; i++)
            {
                outP[i][outP[0].Length - 1] = '*';
            }    
            Queue<char> inPuts = new Queue<char> ();
            for(int i =0; i < inP.Length;i++)
            {
                inPuts.Enqueue(inP[i]);
            }
            for(int l =0; l < key.NewKey.Length;l++)
            {
                int i = key.NewKey[l].Pos ;
                for(int j =0; j <= outP[0].Length - 1&&outP[l][j]!=null ;j++)
                {
                    outP[i][j] = inPuts.Dequeue();
                }   
            }
            StringBuilder sb = new StringBuilder();
            for(int l = 0; l < outP[0].Length; l++)
            {
                for(int i = 0; i < outP.Length; i++)
                {
                    if (outP[i][l]!= '*'&& outP[i][l]!= null)
                    {
                        sb.Append(outP[i][l]);
                    }
                }
            }
            return sb.ToString();
        }
        public Form1()
        {
            InitializeComponent();
            EncryptButton.Enabled = false;
            richTextBox1.Text = Pretzle;
        }
        Random randy = new Random();
        string key = "";
        private void button1_Click_1(object sender, EventArgs e)
        {
            int length = randy.Next(3, 8);
            StringBuilder word = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                word.Append((char)randy.Next(65, 91));
            }
            KeyText.Text = word.ToString();
            key = word.ToString();
            EncryptButton.Enabled = InputText.Text.Length > key.Length * 2 && touched == true;
        }

        private void EncryptButton_ButtonClick(object sender, EventArgs e)
        {
            EncryptedTexBox.Text = Encrypt(InputText.Text.ToLower(), key);
        }
        bool touched = false;
        private void InputText_TextChanged(object sender, EventArgs e)
        {
            if (!touched)
            {
                InputText.Text = "";
                touched = true;
            }
            EncryptButton.Enabled = InputText.Text.Length > key.Length * 2 && touched == true;
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        

        private void DecryptInput_Click(object sender, EventArgs e)
        {
            EncryptedTexBox.Text = Decrypt(key,InputText.Text.ToLower());
        }

        private void KeyText_TextChanged(object sender, EventArgs e)
        {
            key = KeyText.Text;
        }
    }
}
