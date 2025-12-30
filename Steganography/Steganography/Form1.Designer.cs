namespace Steganography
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
            BrandonBox = new PictureBox();
            branduneBut = new Button();
            StanBox = new PictureBox();
            stanBut = new Button();
            branduneDance = new Button();
            doStuf = new Button();
            trackBar1 = new TrackBar();
            trackBar2 = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)BrandonBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)StanBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            SuspendLayout();
            // 
            // BrandonBox
            // 
            BrandonBox.Location = new Point(12, 12);
            BrandonBox.Name = "BrandonBox";
            BrandonBox.Size = new Size(724, 742);
            BrandonBox.TabIndex = 0;
            BrandonBox.TabStop = false;
            // 
            // branduneBut
            // 
            branduneBut.Location = new Point(1409, 30);
            branduneBut.Name = "branduneBut";
            branduneBut.Size = new Size(91, 23);
            branduneBut.TabIndex = 1;
            branduneBut.Text = "createBrandune";
            branduneBut.UseVisualStyleBackColor = true;
            branduneBut.Click += button1_Click;
            // 
            // StanBox
            // 
            StanBox.Location = new Point(742, 12);
            StanBox.Name = "StanBox";
            StanBox.Size = new Size(648, 752);
            StanBox.TabIndex = 3;
            StanBox.TabStop = false;
            // 
            // stanBut
            // 
            stanBut.Location = new Point(1412, 59);
            stanBut.Name = "stanBut";
            stanBut.Size = new Size(91, 23);
            stanBut.TabIndex = 4;
            stanBut.Text = "Create Stan";
            stanBut.UseVisualStyleBackColor = true;
            stanBut.Click += stanBut_Click;
            // 
            // branduneDance
            // 
            branduneDance.Location = new Point(1412, 123);
            branduneDance.Name = "branduneDance";
            branduneDance.Size = new Size(75, 68);
            branduneDance.TabIndex = 5;
            branduneDance.Text = "make Brandune Spin";
            branduneDance.UseVisualStyleBackColor = true;
            branduneDance.Click += branduneDance_Click;
            // 
            // doStuf
            // 
            doStuf.Location = new Point(1428, 311);
            doStuf.Name = "doStuf";
            doStuf.Size = new Size(75, 23);
            doStuf.TabIndex = 6;
            doStuf.Text = "doStuf";
            doStuf.UseVisualStyleBackColor = true;
            doStuf.Click += doStuf_Click;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(1396, 340);
            trackBar1.Maximum = 50;
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(181, 45);
            trackBar1.TabIndex = 7;
            trackBar1.Value = 1;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // trackBar2
            // 
            trackBar2.Location = new Point(1241, 213);
            trackBar2.Maximum = 90;
            trackBar2.Minimum = 1;
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(349, 45);
            trackBar2.TabIndex = 8;
            trackBar2.Value = 1;
            trackBar2.Scroll += trackBar2_Scroll;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1602, 759);
            Controls.Add(trackBar2);
            Controls.Add(trackBar1);
            Controls.Add(doStuf);
            Controls.Add(branduneDance);
            Controls.Add(stanBut);
            Controls.Add(StanBox);
            Controls.Add(branduneBut);
            Controls.Add(BrandonBox);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)BrandonBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)StanBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox BrandonBox;
        private Button branduneBut;
        private PictureBox StanBox;
        private Button stanBut;
        private Button branduneDance;
        private Button doStuf;
        private TrackBar trackBar1;
        private TrackBar trackBar2;
    }
}
