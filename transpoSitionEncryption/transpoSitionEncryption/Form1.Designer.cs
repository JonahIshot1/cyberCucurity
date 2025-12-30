namespace transpoSitionEncryption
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
            KeyText = new TextBox();
            keyMaker = new Button();
            InputText = new TextBox();
            statusStrip1 = new StatusStrip();
            EncryptButton = new ToolStripSplitButton();
            DecryptInput = new ToolStripDropDownButton();
            EncryptedTexBox = new TextBox();
            richTextBox1 = new RichTextBox();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // KeyText
            // 
            KeyText.Location = new Point(12, 23);
            KeyText.Name = "KeyText";
            KeyText.Size = new Size(100, 23);
            KeyText.TabIndex = 0;
            KeyText.TextChanged += KeyText_TextChanged;
            // 
            // keyMaker
            // 
            keyMaker.Location = new Point(134, 12);
            keyMaker.Name = "keyMaker";
            keyMaker.Size = new Size(75, 43);
            keyMaker.TabIndex = 1;
            keyMaker.Text = "generate key";
            keyMaker.UseVisualStyleBackColor = true;
            keyMaker.Click += button1_Click_1;
            // 
            // InputText
            // 
            InputText.Location = new Point(12, 61);
            InputText.Multiline = true;
            InputText.Name = "InputText";
            InputText.Size = new Size(441, 170);
            InputText.TabIndex = 2;
            InputText.Tag = "Unencrypted text";
            InputText.Text = "Unencrypted text";
            InputText.TextChanged += InputText_TextChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { EncryptButton, DecryptInput });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // EncryptButton
            // 
            EncryptButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EncryptButton.Image = (Image)resources.GetObject("EncryptButton.Image");
            EncryptButton.ImageTransparentColor = Color.Magenta;
            EncryptButton.Name = "EncryptButton";
            EncryptButton.Size = new Size(63, 20);
            EncryptButton.Text = "Encrypt";
            EncryptButton.ButtonClick += EncryptButton_ButtonClick;
            // 
            // DecryptInput
            // 
            DecryptInput.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DecryptInput.Image = (Image)resources.GetObject("DecryptInput.Image");
            DecryptInput.ImageTransparentColor = Color.Magenta;
            DecryptInput.Name = "DecryptInput";
            DecryptInput.Size = new Size(85, 20);
            DecryptInput.Text = "Decrypt Text";
            DecryptInput.Click += DecryptInput_Click;
            // 
            // EncryptedTexBox
            // 
            EncryptedTexBox.Location = new Point(12, 249);
            EncryptedTexBox.Multiline = true;
            EncryptedTexBox.Name = "EncryptedTexBox";
            EncryptedTexBox.Size = new Size(441, 176);
            EncryptedTexBox.TabIndex = 4;
            EncryptedTexBox.Text = "Encrypted text";
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Segoe UI Emoji", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(470, 23);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(146, 125);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(EncryptedTexBox);
            Controls.Add(statusStrip1);
            Controls.Add(InputText);
            Controls.Add(keyMaker);
            Controls.Add(KeyText);
            Name = "Form1";
            Text = "Form1";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox KeyText;
        private Button keyMaker;
        private TextBox InputText;
        private StatusStrip statusStrip1;
        private ToolStripSplitButton EncryptButton;
        private TextBox EncryptedTexBox;
        private RichTextBox richTextBox1;
        private ToolStripDropDownButton DecryptInput;
    }
}
