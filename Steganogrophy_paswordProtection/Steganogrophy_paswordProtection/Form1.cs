using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Steganogrophy_paswordProtection
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[] fibinachi = { 1, 2, 3, 5, 8, 13, 21, 34, 55, 89, 144, 233, 377, 610, 987, 1597 };
        Bitmap input;
        Bitmap encrypted;
        Point key;
        string keyS;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var result = saveFileDialog1.ShowDialog();
            if (result != DialogResult.OK) return;
            InputBox.Image.Save(saveFileDialog1.FileName);
        }
        public static int[] CharToBits(char c)
        {
            int[] bits = new int[8];
            byte value = (byte)c; // ASCII value

            for (int i = 7; i >= 0; i--)
            {
                bits[7 - i] = (value >> i) & 1;
            }

            return bits;
        }

        public static char BitsToChar(int[] bits)
        {
            byte value = 0;

            for (int i = 0; i < 8; i++)
            {
                value |= (byte)(bits[i] << (7 - i));
            }

            return (char)value;
        }
        int[] posToBits(int value)
        {
            int[] bits = new int[10];
            for (int i = 9; i >= 0; i--)
                bits[9 - i] = (value >> i) & 1;
            return bits;
        }
        int bitsToPos(int[] bits)
        {
            int value = 0;
            for (int i = 0; i < 10; i++)
                value |= bits[i] << (9 - i);
            return value;
        }
        static string ToBase26(int number)
        {
            if (number == 0) return "A";
            StringBuilder sb = new StringBuilder();
            while (number > 0)
            {
                int remainder = number % 26;
                sb.Insert(0, (char)('A' + remainder));
                number /= 26;
            }
            return sb.ToString();
        }

        static int FromBase26(string str)
        {
            int number = 0;
            for (int i = 0; i < str.Length; i++)
            {
                number = number * 26 + (str[i] - 'A');
            }
            return number;
        }

        static string PointToBase26String(Point point)
        {
            string xStr = ToBase26(point.X);
            string yStr = ToBase26(point.Y);
            return $"{xStr},{yStr}";
        }

        static Point Base26StringToPoint(string str)
        {
            string[] parts = str.Split(',');
            int x = FromBase26(parts[0]);
            int y = FromBase26(parts[1]);
            return new Point(x, y);
        }
        Point GenerateKey(Bitmap image, string pasword)
        {
            Bitmap outP = (Bitmap)image.Clone();
            Random randy = new Random();
            Point[] locations = new Point[pasword.Length];
            bool overlap;
            for (int i = 0; i < pasword.Length; i++)
            {
                int x = randy.Next(image.Width - (8 + 21));
                int y = randy.Next(image.Height - (8 + 21));
                overlap = false;
                for (int l = 0; l < i; l++)
                {
                    if (x == locations[l].X)
                    {
                        if (locations[l].Y < y && locations[l].Y + 8 > y)
                        {
                            i--;
                            break;
                            overlap = true;
                        }
                    }
                }
                if (!overlap) locations[i] = new Point(x, y);

            }
            for (int i = 0; i < locations.Length; i++)
            {
                int[] binaryVal = CharToBits(pasword[i]);
                for (int l = 0; l < 8; l++)
                {
                    Color ogPixel = image.GetPixel(locations[i].X + l, locations[i].Y);
                    int redVal = (ogPixel.R & 0b11111110) | binaryVal[l];
                    Color newCol = Color.FromArgb(ogPixel.A, redVal, ogPixel.G, ogPixel.B);
                    outP.SetPixel(locations[i].X + l, locations[i].Y, newCol);
                }
            }
            int[] count = posToBits(locations.Length);
            for (int i = 0; i < 10; i++)
            {
                Color og = image.GetPixel(locations[0].X + 18 + i, locations[0].Y);
                int newR = (og.R & 0b11111110) | count[i];
                Color newCol = Color.FromArgb(og.A, newR, og.B, og.G);
                outP.SetPixel(locations[0].X + 18 + i, locations[0].Y, newCol);
            }
            for (int i = 0; i < locations.Length - 1; i++)
            {
                Point nextLocation = locations[i + 1];
                int[] posBytesX = posToBits(nextLocation.X);
                int[] posBytesY = posToBits(nextLocation.Y);
                for (int l = 0; l < 10; l++)
                {
                    Color og = image.GetPixel(locations[i].X + 8 + l, locations[i].Y);
                    int newG = (og.G & 0b11111110) | posBytesX[l];
                    int newB = (og.B & 0b11111110) | posBytesY[l];
                    Color newCol = Color.FromArgb(og.A, og.R, newG, newB);
                    outP.SetPixel(locations[i].X + 8 + l, locations[i].Y, newCol);
                }
            }
            encrypted = outP;
            return locations[0];

        }
        //G == x &&& B ==Y
        string decrypt(Bitmap image, Point key)
        {
            Stack<Point> keyyS = new Stack<Point>();
            keyyS.Push(key);
            int[] countBits = new int[10];
            for (int i = 0; i < 10; i++)
            {
                countBits[i] = image.GetPixel(key.X + 18 + i, key.Y).R & 00000001;
            }
            int count = bitsToPos(countBits) - 1;
            for (int l = 0; l < count; l++)
            {
                Point start = keyyS.Peek();
                int[] xBits = new int[10];
                int[] yBits = new int[10];
                for (int i = 8; i < 18; i++)
                {
                    int GVal = image.GetPixel(start.X + i, start.Y).G;
                    xBits[i - 8] = GVal & 00000001;
                    int BVal = image.GetPixel(start.X + i, start.Y).B;
                    yBits[i - 8] = BVal & 00000001;
                }
                keyyS.Push(new Point(bitsToPos(xBits), bitsToPos(yBits)));
            }
            StringBuilder sb = new StringBuilder();
            Point[] keyy = new Point[keyyS.Count];
            for (int i = keyyS.Count - 1; i > -1; i--)
            {
                keyy[i] = keyyS.Pop();
            }
            for (int i = 0; i < keyy.Length; i++)
            {
                int[] CharBits = new int[8];
                for (int l = 0; l < 8; l++)
                {
                    int redVal = image.GetPixel(keyy[i].X + l, keyy[i].Y).R;
                    CharBits[l] = redVal & 00000001;
                }
                sb.Append(BitsToChar(CharBits));

            }
            return sb.ToString();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            input = new Bitmap("\\\\GMRDC1\\Folder Redirection\\jonah.Plishner\\Documents\\GitHub\\cyber security\\Steganogrophy_paswordProtection\\Steganogrophy_paswordProtection\\brandon.jfif");
            EncryptBut.Enabled = false;
            FindPaswordBut.Enabled = false;
            ImageLoader.Enabled = true;
            PascodeAdd.Enabled = false;
            saveBut.Enabled = false;
        }

        private void EncryptBut_Click(object sender, EventArgs e)
        {
            key = GenerateKey(input, PaswordBox.Text);
            EncryptBox.Image = encrypted;
            EncryptBox.SizeMode = PictureBoxSizeMode.Zoom;
            saveBut.Enabled = true;
            keyBox.Text = PointToBase26String(key);
        }


        private void PaswordBox_TextChanged(object sender, EventArgs e)
        {
            EncryptBut.Enabled = PaswordBox.Text.Length > 2;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void PaswordRetriveBox_TextChanged(object sender, EventArgs e)
        {
            if (PaswordRetriveBox.Text.Length > 2 && encrypted != null)
            {
                FindPaswordBut.Enabled = true;
            }
        }

        private void FindPaswordBut_Click(object sender, EventArgs e)
        {
            string[] AllPaswords = decrypt(encrypted, key).Split('|');
            string paswordName = PaswordRetriveBox.Text;
            for (int i = 0; i < AllPaswords.Length; i++)
            {
                if (AllPaswords[i].Length < paswordName.Length) continue;
                if (AllPaswords[i].Substring(0, paswordName.Length) == paswordName)
                {
                    string[] outP = AllPaswords[i].Split(',');
                    paswordOutPBox.Text = outP[1];
                    return;
                }
            }
            paswordOutPBox.Text = "NON VALID PASWORD (check for input spelling, or that you inserted the pasword correctly)";

        }
        private void ImageLoader_Click(object sender, EventArgs e)
        {
            InputBox.Image = input;
            InputBox.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void PascodeAdd_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(decrypt(encrypted, key));
            sb.Append('|');
            sb.Append(addTextBox.Text);
            key = GenerateKey(input, sb.ToString());
            EncryptBox.Image = encrypted;
            EncryptBox.SizeMode = PictureBoxSizeMode.Zoom;
            keyBox.Text = PointToBase26String(key);
        }

        private void addTextBox_TextChanged(object sender, EventArgs e)
        {
            if (Text.Length > 4 && encrypted != null)
            {
                PascodeAdd.Enabled = true;
            }
        }

        private void saveBut_Click(object sender, EventArgs e)
        {

        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void EncryptBox_Click(object sender, EventArgs e)
        {
            var result = saveFileDialog1.ShowDialog();
            if (result != DialogResult.OK) return;
            InputBox.Image.Save(saveFileDialog1.FileName);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            key = Base26StringToPoint(oldKeyBox.Text);

        }

        private void oldEncrypt_Click(object sender, EventArgs e)
        {
            var result = openFileDialog1.ShowDialog();
            if (result != DialogResult.OK) return;
            Bitmap bitmap = new(openFileDialog1.FileName);
            encrypted = bitmap;
        }
    }
}
