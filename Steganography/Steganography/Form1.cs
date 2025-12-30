using System.Drawing.Drawing2D;

namespace Steganography
{
    public partial class Form1 : Form
    {
        Bitmap branduneOriginal;
        Bitmap imageBrandune;
        Bitmap imageStan;
        bool stanOn = false;
        bool branduneOn = false;

        int size = 1;
        int speed =1;
        public Form1()
        {
            InitializeComponent();
        }
        async void spin(int sped, Bitmap image)
        {
            for (int i = 0; i < 360; i++)
            {
                Bitmap temp;
                await Task.Delay(50);
                temp = RotateBitmap(image, i);
                BrandonBox.Image = temp;
            }
        }
        public static Bitmap RotateBitmap(Bitmap source, float angle)
        {
            Bitmap rotated = new Bitmap(source.Width, source.Height);
            rotated.SetResolution(source.HorizontalResolution, source.VerticalResolution);

            using (Graphics g = Graphics.FromImage(rotated))
            {
                g.Clear(Color.Transparent);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Move rotation point to center
                g.TranslateTransform(source.Width / 2f, source.Height / 2f);
                g.RotateTransform(angle);
                g.TranslateTransform(-source.Width / 2f, -source.Height / 2f);

                // Draw rotated image
                g.DrawImage(source, new Point(0, 0));
            }

            return rotated;
        }
        void makeBoarder(int size, Bitmap image, Color col)
        {
            int height = image.Height;
            int width = image.Width;
            for (int i = 0; i < width; i++)
            {
                for (int l = 0; l < size; l++)
                {
                    image.SetPixel(i, l, col);
                    image.SetPixel(i, height - size + l, col);
                }
            }
            for (int i = 0; i < height; i++)
            {
                for (int l = 0; l < size; l++)
                {
                    image.SetPixel(l, i, col);
                    image.SetPixel(height - size + l, i, col);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            imageStan = new Bitmap("\\\\GMRDC1\\Folder Redirection\\jonah.Plishner\\Documents\\GitHub\\cyber security\\Steganography\\Steganography\\stan_anna.jpg");
            imageBrandune = new Bitmap("\\\\GMRDC1\\Folder Redirection\\jonah.Plishner\\Documents\\GitHub\\cyber security\\Steganography\\Steganography\\brandon.jfif");
            branduneOriginal = imageBrandune;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            imageBrandune = branduneOriginal;
            branduneOn = !branduneOn;
            if (branduneOn)
            {
                BrandonBox.Image = imageBrandune;
                BrandonBox.SizeMode = PictureBoxSizeMode.Zoom;
                return;
            }
            BrandonBox.Image = null;
        }

        private void stanBut_Click(object sender, EventArgs e)
        {
            stanOn = !stanOn;
            if (stanOn)
            {
                StanBox.Image = imageStan;
                StanBox.SizeMode = PictureBoxSizeMode.Zoom;
                return;
            }
            StanBox.Image = null;
        }

        private void branduneDance_Click(object sender, EventArgs e)
        {
            spin(speed, imageBrandune);
        }

        private void doStuf_Click(object sender, EventArgs e)
        {
            makeBoarder(size, imageBrandune, Color.BlueViolet);
            BrandonBox.Image = imageBrandune;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            size = trackBar1.Value;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            //speed = trackBar2.Value;
            imageBrandune = RotateBitmap(branduneOriginal, trackBar2.Value);
            BrandonBox.Image = imageBrandune;
        }
    }
}

