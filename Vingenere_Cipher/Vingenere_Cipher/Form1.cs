using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vingenere_Cipher
{
    public partial class Form1 : Form
    {
        char[][] tabula;
        public Form1()
        {
            InitializeComponent();
            tabula = GenerateTabua();
            EncryptBut.Enabled = false;
        }
        //start 300/15 size 15x15
        void makeX(int posX, int posY, Label[][] labs, Color col)
        {
            for (int i = 0; i < labs[posX].Length; i++)
            {
                labs[posX][i].BackColor = col;
            }
            for (int i = 0; i < labs.Length; i++)
            {
                labs[i][posY].BackColor = col;
            }
        }
        async void animateEncrypt(string inP, string key, char[][] tab, int speed)
        {
            Label[][] labels = new Label[tab.Length][];
            for (int i = 0; i < tab[0].Length; i++)
            {
                labels[i] = new Label[26];
            }
            for (int i = 0; i < tab.Length; i++)
            {
                for (int l = 0; l < tab[0].Length; l++)
                {
                    Label lbl = new Label();
                    lbl.Size = new Size(25, 25);
                    lbl.Location = new Point(300 + 25 * i, 15 + 25 * l);
                    lbl.Text = tab[i][l].ToString();
                    lbl.BorderStyle = BorderStyle.FixedSingle;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Segoe UI", 15);
                    labels[i][l] = lbl;
                    Controls.Add(lbl);
                }
            }
            for (int i = 0; i < inP.Length; i++)
            {
                if (inP[i] - 65 > 26 || inP[i] - 65 < 0) { continue; }
                char letter = tabula[inP[i] - 'A'][key[i] - 'A'];
                makeX(inP[i] - 'A', key[i] - 'A', labels, Color.BlueViolet);
                labels[inP[i] - 'A'][key[i] - 'A'].BackColor = Color.Red;
                await Task.Delay(speed);
                makeX(inP[i] - 'A', key[i] - 'A', labels, Color.White);
                labels[inP[i] - 'A'][key[i] - 'A'].BackColor = Color.White;
            }
            for (int i = 0; i < tab.Length; i++)
            {
                for (int l = 0; l < tab[0].Length; l++)
                {
                    Controls.Remove(labels[i][l]);
                }
            }


        }
        async void animateDecrypt(string inP, string key, char[][] tab, int speed)
        {
            Label[][] labels = new Label[tab.Length][];
            for (int i = 0; i < tab[0].Length; i++)
            {
                labels[i] = new Label[26];
            }
            for (int i = 0; i < tab.Length; i++)
            {
                for (int l = 0; l < tab[0].Length; l++)
                {
                    Label lbl = new Label();
                    lbl.Size = new Size(25, 25);
                    lbl.Location = new Point(300 + 25 * i, 15 + 25 * l);
                    lbl.Text = tab[i][l].ToString();
                    lbl.BorderStyle = BorderStyle.FixedSingle;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Segoe UI", 15);
                    labels[i][l] = lbl;
                    Controls.Add(lbl);
                }
            }
            for (int i = 0; i < inP.Length; i++)
            {
                if (inP[i] - 65 > 26 || inP[i] - 65 < 0)
                {
                    continue;
                }
                for (int l = 0; l < tab[key[i] - 'A'].Length; l++)
                {
                    labels[key[i] - 'A'][l].BackColor = Color.Plum;
                    await Task.Delay(speed / 15);
                    if (tab[key[i] - 'A'][l] == inP[i])
                    {
                        for (int j = 0; j <= key[i] - 'A'; j++)
                        {
                            labels[j][l].BackColor = Color.Plum;
                        }
                        labels[0][l].BackColor = Color.Red;
                    }
                    await Task.Delay(speed / 2);
                    makeX(key[i] - 'A',l,labels,Color.White);
                    break;
                }
            }
            for (int i = 0; i < tab.Length; i++)
            {
                for (int l = 0; l < tab[0].Length; l++)
                {
                    Controls.Remove(labels[i][l]);
                }
            }

        }
        char[][] GenerateTabua()
        {
            char[][] outP = new char[26][];
            for (int i = 0; i < outP.Length; i++)
            {
                outP[i] = new char[26];
                outP[i][0] = (char)(i + 'A');
            }
            for (int i = 0; i < outP.Length; i++)
            {
                for (int l = 1; l < outP[0].Length; l++)
                {

                    char letter = (char)((((outP[i][0]) - 'A' + l) % 26) + 'A');
                    outP[i][l] = letter;
                }
            }
            return outP;
        }
        string MakeKey(string Key, string InP)
        {
            StringBuilder sb = new StringBuilder();
            int pos = 0;
            for (int i = 0; i < InP.Length; i++)
            {
                if (((int)InP[i]) - 65 < 0 || ((int)InP[i]) - 65 > 25)
                {
                    sb.Append(InP[i]);
                    continue;
                }
                sb.Append(Key[pos]);
                pos++;
                if (pos >= Key.Length)
                {
                    pos = 0;
                }
            }
            return sb.ToString().ToUpper();
        }
        string Encrypt(string inP, string key)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < inP.Length; i++)
            {
                if (inP[i] - 65 > 26 || inP[i] - 65 < 0)
                {
                    sb.Append(inP[i]);
                    continue;
                }
                char letter = tabula[inP[i] - 65][key[i] - 65];
                sb.Append(letter);
            }
            return sb.ToString();
        }

        string decrypt(string inP, string key, char[][] tab)
        {
            StringBuilder sb = new StringBuilder();
            for (int i =0; i <inP.Length;i++)
            {
                if (inP[i] - 65 > 26 || inP[i] - 65 < 0)
                {
                    sb.Append(inP[i]);
                    continue;
                }
                for (int l = 0; l < tab[0].Length; l++)
                {
                    if (tab[key[i]-'A'][l] == inP[i])
                    {
                        sb.Append(tab[0][l]);
                        break;
                    }
                }
            }
            return sb.ToString();
        }

        int Speed = 100;
        string OriginalKey = "";
        string InPutText = "";
        string extendedKey = "";
        string encrypteText = "";
        string decrypted = "";
        private void KeyBox_TextChanged(object sender, EventArgs e)
        {
            OriginalKey = KeyBox.Text.ToUpper();
            if (InPutText.Length / 2 < OriginalKey.Length)
            {
                makeKeyBut.Enabled = false;
            }
            else
            {
                makeKeyBut.Enabled = true;
            }
        }

        private void InputTextBox_TextChanged(object sender, EventArgs e)
        {
            InPutText = InputTextBox.Text.ToUpper();
            OriginalKey = KeyBox.Text;
            if (InPutText.Length / 2 < OriginalKey.Length)
            {
                makeKeyBut.Enabled = false;
            }
            else
            {
                makeKeyBut.Enabled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void makeKeyBut_Click(object sender, EventArgs e)
        {
            if (InPutText.Length > OriginalKey.Length)
            {
                extendedKey = MakeKey(OriginalKey, InPutText);
            }
            ExtendedKey.Text = extendedKey;
            EncryptBut.Enabled = true;

        }
        private void EncryptBut_Click(object sender, EventArgs e)
        {
            OutPutBox.Text = Encrypt(InPutText, extendedKey);
            encrypteText = OutPutBox.Text;
            animateEncrypt(InPutText, extendedKey, tabula, Speed);
        }

        private void OutPut_Click(object sender, EventArgs e)
        {

        }

        private void OutPutBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void SpeedBar_Scroll(object sender, EventArgs e)
        {
            Speed = SpeedBar.Value;
        }

        private void DecryptBut_Click(object sender, EventArgs e)
        {
            OutPutBox.Text = decrypt(InPutText, extendedKey,tabula);
            decrypted = OutPutBox.Text;
            animateDecrypt(InPutText, extendedKey, tabula, Speed);
        }
    }
}
