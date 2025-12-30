namespace Steganogrophy_paswordProtection
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            InputBox = new PictureBox();
            saveFileDialog1 = new SaveFileDialog();
            ImageLoader = new Button();
            EncryptBut = new Button();
            EncryptBox = new PictureBox();
            PaswordBox = new TextBox();
            PaswordRetriveBox = new TextBox();
            FindPaswordBut = new Button();
            textBox1 = new TextBox();
            paswordOutPBox = new TextBox();
            addTextBox = new TextBox();
            PascodeAdd = new Button();
            oldEncrypt = new PictureBox();
            oldKeyBox = new TextBox();
            saveBut = new Button();
            label1 = new Label();
            keyBox = new TextBox();
            loadOld = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)InputBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EncryptBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)oldEncrypt).BeginInit();
            SuspendLayout();
            // 
            // InputBox
            // 
            InputBox.BorderStyle = BorderStyle.FixedSingle;
            InputBox.Location = new Point(12, 12);
            InputBox.Name = "InputBox";
            InputBox.Size = new Size(400, 400);
            InputBox.TabIndex = 0;
            InputBox.TabStop = false;
            InputBox.Click += pictureBox1_Click;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.FileOk += saveFileDialog1_FileOk;
            // 
            // ImageLoader
            // 
            ImageLoader.Location = new Point(418, 12);
            ImageLoader.Name = "ImageLoader";
            ImageLoader.Size = new Size(75, 400);
            ImageLoader.TabIndex = 1;
            ImageLoader.Text = "Load Image";
            ImageLoader.UseVisualStyleBackColor = true;
            ImageLoader.Click += ImageLoader_Click;
            // 
            // EncryptBut
            // 
            EncryptBut.Location = new Point(905, 12);
            EncryptBut.Name = "EncryptBut";
            EncryptBut.Size = new Size(75, 400);
            EncryptBut.TabIndex = 3;
            EncryptBut.Text = "Generate Encryption";
            EncryptBut.UseVisualStyleBackColor = true;
            EncryptBut.Click += EncryptBut_Click;
            // 
            // EncryptBox
            // 
            EncryptBox.Location = new Point(986, 12);
            EncryptBox.Name = "EncryptBox";
            EncryptBox.Size = new Size(400, 400);
            EncryptBox.TabIndex = 4;
            EncryptBox.TabStop = false;
            EncryptBox.Click += EncryptBox_Click;
            // 
            // PaswordBox
            // 
            PaswordBox.Location = new Point(499, 62);
            PaswordBox.Multiline = true;
            PaswordBox.Name = "PaswordBox";
            PaswordBox.Size = new Size(400, 350);
            PaswordBox.TabIndex = 5;
            PaswordBox.TextChanged += PaswordBox_TextChanged;
            // 
            // PaswordRetriveBox
            // 
            PaswordRetriveBox.Location = new Point(4, 439);
            PaswordRetriveBox.Name = "PaswordRetriveBox";
            PaswordRetriveBox.PlaceholderText = "what pasword do you want to retrive";
            PaswordRetriveBox.Size = new Size(205, 23);
            PaswordRetriveBox.TabIndex = 6;
            PaswordRetriveBox.TextChanged += PaswordRetriveBox_TextChanged;
            // 
            // FindPaswordBut
            // 
            FindPaswordBut.Location = new Point(215, 439);
            FindPaswordBut.Name = "FindPaswordBut";
            FindPaswordBut.Size = new Size(75, 23);
            FindPaswordBut.TabIndex = 7;
            FindPaswordBut.Text = "retrive";
            FindPaswordBut.UseVisualStyleBackColor = true;
            FindPaswordBut.Click += FindPaswordBut_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(499, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(400, 53);
            textBox1.TabIndex = 8;
            textBox1.Text = "Insert your pascode ( sperate name of pascode and actual pascode with \",\" and seperate pasawords with \"|\", DONT ADD EXTRA SPACES)";
            // 
            // paswordOutPBox
            // 
            paswordOutPBox.Location = new Point(296, 440);
            paswordOutPBox.Name = "paswordOutPBox";
            paswordOutPBox.Size = new Size(603, 23);
            paswordOutPBox.TabIndex = 9;
            // 
            // addTextBox
            // 
            addTextBox.Location = new Point(4, 485);
            addTextBox.Multiline = true;
            addTextBox.Name = "addTextBox";
            addTextBox.PlaceholderText = "add aditional pascodes use same conventions as before";
            addTextBox.Size = new Size(299, 79);
            addTextBox.TabIndex = 10;
            addTextBox.TextChanged += addTextBox_TextChanged;
            // 
            // PascodeAdd
            // 
            PascodeAdd.Location = new Point(309, 485);
            PascodeAdd.Name = "PascodeAdd";
            PascodeAdd.Size = new Size(75, 80);
            PascodeAdd.TabIndex = 11;
            PascodeAdd.Text = "Add Pascode";
            PascodeAdd.UseVisualStyleBackColor = true;
            PascodeAdd.Click += PascodeAdd_Click;
            // 
            // oldEncrypt
            // 
            oldEncrypt.Location = new Point(4, 570);
            oldEncrypt.Name = "oldEncrypt";
            oldEncrypt.Size = new Size(400, 400);
            oldEncrypt.TabIndex = 12;
            oldEncrypt.TabStop = false;
            oldEncrypt.Click += oldEncrypt_Click;
            // 
            // oldKeyBox
            // 
            oldKeyBox.Location = new Point(410, 570);
            oldKeyBox.Multiline = true;
            oldKeyBox.Name = "oldKeyBox";
            oldKeyBox.PlaceholderText = "Old key";
            oldKeyBox.Size = new Size(182, 400);
            oldKeyBox.TabIndex = 13;
            // 
            // saveBut
            // 
            saveBut.Location = new Point(1392, 12);
            saveBut.Name = "saveBut";
            saveBut.Size = new Size(75, 400);
            saveBut.TabIndex = 14;
            saveBut.Text = "Save Image";
            saveBut.UseVisualStyleBackColor = true;
            saveBut.Click += saveBut_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(986, 415);
            label1.Name = "label1";
            label1.Size = new Size(26, 15);
            label1.TabIndex = 15;
            label1.Text = "Key";
            // 
            // keyBox
            // 
            keyBox.Location = new Point(986, 440);
            keyBox.Name = "keyBox";
            keyBox.Size = new Size(481, 23);
            keyBox.TabIndex = 16;
            // 
            // loadOld
            // 
            loadOld.Location = new Point(609, 570);
            loadOld.Name = "loadOld";
            loadOld.Size = new Size(75, 400);
            loadOld.TabIndex = 17;
            loadOld.Text = "load old Stuf";
            loadOld.UseVisualStyleBackColor = true;
            loadOld.Click += button1_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1476, 1014);
            Controls.Add(loadOld);
            Controls.Add(keyBox);
            Controls.Add(label1);
            Controls.Add(saveBut);
            Controls.Add(oldKeyBox);
            Controls.Add(oldEncrypt);
            Controls.Add(PascodeAdd);
            Controls.Add(addTextBox);
            Controls.Add(paswordOutPBox);
            Controls.Add(textBox1);
            Controls.Add(FindPaswordBut);
            Controls.Add(PaswordRetriveBox);
            Controls.Add(PaswordBox);
            Controls.Add(EncryptBox);
            Controls.Add(EncryptBut);
            Controls.Add(ImageLoader);
            Controls.Add(InputBox);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)InputBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)EncryptBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)oldEncrypt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox InputBox;
        private SaveFileDialog saveFileDialog1;
        private Button ImageLoader;
        private Button EncryptBut;
        private PictureBox EncryptBox;
        private TextBox PaswordBox;
        private TextBox PaswordRetriveBox;
        private Button FindPaswordBut;
        private TextBox textBox1;
        private TextBox paswordOutPBox;
        private TextBox addTextBox;
        private Button PascodeAdd;
        private PictureBox oldEncrypt;
        private TextBox oldKeyBox;
        private Button saveBut;
        private Label label1;
        private TextBox keyBox;
        private Button loadOld;
        private OpenFileDialog openFileDialog1;
    }
}
