namespace Vingenere_Cipher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            KeyBox = new TextBox();
            ExtendedKey = new Label();
            InputTextBox = new TextBox();
            statusStrip1 = new StatusStrip();
            makeKeyBut = new ToolStripDropDownButton();
            EncryptBut = new ToolStripDropDownButton();
            OutPutBox = new TextBox();
            SpeedBar = new TrackBar();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            DecryptBut = new ToolStripDropDownButton();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SpeedBar).BeginInit();
            SuspendLayout();
            // 
            // KeyBox
            // 
            KeyBox.Location = new Point(12, 12);
            KeyBox.Name = "KeyBox";
            KeyBox.PlaceholderText = "Insert Key";
            KeyBox.Size = new Size(78, 23);
            KeyBox.TabIndex = 0;
            KeyBox.TextChanged += KeyBox_TextChanged;
            // 
            // ExtendedKey
            // 
            ExtendedKey.AutoSize = true;
            ExtendedKey.BorderStyle = BorderStyle.FixedSingle;
            ExtendedKey.Location = new Point(12, 63);
            ExtendedKey.Name = "ExtendedKey";
            ExtendedKey.Size = new Size(80, 17);
            ExtendedKey.TabIndex = 1;
            ExtendedKey.Text = "extended Key";
            ExtendedKey.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // InputTextBox
            // 
            InputTextBox.Location = new Point(122, 12);
            InputTextBox.Multiline = true;
            InputTextBox.Name = "InputTextBox";
            InputTextBox.PlaceholderText = "Insert Text to encrypt";
            InputTextBox.Size = new Size(176, 68);
            InputTextBox.TabIndex = 2;
            InputTextBox.TextChanged += InputTextBox_TextChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { makeKeyBut, EncryptBut, DecryptBut });
            statusStrip1.Location = new Point(0, 658);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1023, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // makeKeyBut
            // 
            makeKeyBut.DisplayStyle = ToolStripItemDisplayStyle.Text;
            makeKeyBut.Image = (Image)resources.GetObject("makeKeyBut.Image");
            makeKeyBut.ImageTransparentColor = Color.Magenta;
            makeKeyBut.Name = "makeKeyBut";
            makeKeyBut.Size = new Size(89, 20);
            makeKeyBut.Text = "Generate Key";
            makeKeyBut.Click += makeKeyBut_Click;
            // 
            // EncryptBut
            // 
            EncryptBut.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EncryptBut.Image = (Image)resources.GetObject("EncryptBut.Image");
            EncryptBut.ImageTransparentColor = Color.Magenta;
            EncryptBut.Name = "EncryptBut";
            EncryptBut.Size = new Size(84, 20);
            EncryptBut.Text = "Encrypt Text";
            EncryptBut.Click += EncryptBut_Click;
            // 
            // OutPutBox
            // 
            OutPutBox.Location = new Point(12, 97);
            OutPutBox.Multiline = true;
            OutPutBox.Name = "OutPutBox";
            OutPutBox.PlaceholderText = "Output: ";
            OutPutBox.Size = new Size(286, 129);
            OutPutBox.TabIndex = 4;
            OutPutBox.TextChanged += OutPutBox_TextChanged;
            // 
            // SpeedBar
            // 
            SpeedBar.LargeChange = 100;
            SpeedBar.Location = new Point(12, 295);
            SpeedBar.Maximum = 1500;
            SpeedBar.Minimum = 150;
            SpeedBar.Name = "SpeedBar";
            SpeedBar.Size = new Size(286, 45);
            SpeedBar.TabIndex = 5;
            SpeedBar.Value = 1000;
            SpeedBar.Scroll += SpeedBar_Scroll;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 266);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(222, 23);
            textBox1.TabIndex = 6;
            textBox1.Text = "Speed bar (MS per frame for visulization)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 343);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 7;
            label1.Text = "150ms";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(260, 343);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 8;
            label2.Text = "1500ms";
            // 
            // DecryptBut
            // 
            DecryptBut.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DecryptBut.Image = (Image)resources.GetObject("DecryptBut.Image");
            DecryptBut.ImageTransparentColor = Color.Magenta;
            DecryptBut.Name = "DecryptBut";
            DecryptBut.Size = new Size(61, 20);
            DecryptBut.Text = "Decrypt";
            DecryptBut.Click += DecryptBut_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1023, 680);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(SpeedBar);
            Controls.Add(OutPutBox);
            Controls.Add(statusStrip1);
            Controls.Add(InputTextBox);
            Controls.Add(ExtendedKey);
            Controls.Add(KeyBox);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SpeedBar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox KeyBox;
        private Label ExtendedKey;
        private TextBox InputTextBox;
        private StatusStrip statusStrip1;
        private ToolStripDropDownButton makeKeyBut;
        private ToolStripDropDownButton EncryptBut;
        private TextBox OutPutBox;
        private TrackBar SpeedBar;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private ToolStripDropDownButton DecryptBut;
    }
}
