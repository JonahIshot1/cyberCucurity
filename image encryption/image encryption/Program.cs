using System.Drawing;
using System.Text;

namespace image_encryption
{
    internal class Program
    {
        static Bitmap makeKey(Bitmap input)
        {
            Random rand = new Random();
            Bitmap outP = new Bitmap(input.Width, input.Height);
            for (int i = 0; i < input.Width; i++)
            {
                for (int l = 0; l < input.Height; l++)
                {
                    outP.SetPixel(i, l, Color.FromArgb(rand.Next(1, 255), rand.Next(1, 255), rand.Next(1, 255), rand.Next(1, 255)));
                }
            }
            return outP;
        }
        static Bitmap hideKey(Bitmap input)
        {
            Random rand = new Random();
            Bitmap outP = new Bitmap(input.Width, input.Height);
            for(int i =0; i < outP.Width; i ++)
            {
                for(int l =0; l < outP.Height;l++)
                {
                    outP.SetPixel(i, l, Color.FromArgb(255-input.GetPixel(i,l).A, rand.Next(1, 255), rand.Next(1, 255), rand.Next(1, 255)));
                }
            }
            return outP;
        }
        static Bitmap hide(Bitmap input, Bitmap key)
        {
            Bitmap outP = new Bitmap(input.Width, input.Height);

            for (int i = 0; i < input.Width; i++)
            {
                for (int l = 0; l < input.Height; l++)
                {

                    outP.SetPixel(
                        i,
                        l,
                        Color.FromArgb(
                            input.GetPixel(i, l).A + key.GetPixel(i, l).A,
                            input.GetPixel(i, l).R,
                            input.GetPixel(i, l).G,
                            input.GetPixel(i, l).B
                        )
                    );
                }
            }
            return outP;
        }
        static Bitmap Encrypt(Bitmap input, Bitmap key)
        {
            Bitmap outP = new Bitmap(input.Width, input.Height);

            for (int i = 0; i < input.Width; i++)
            {
                for (int l = 0; l < input.Height; l++)
                {

                    outP.SetPixel(
                        i,
                        l,
                        Color.FromArgb(
                            input.GetPixel(i, l).A ^ key.GetPixel(i, l).A,
                            input.GetPixel(i, l).R ^ key.GetPixel(i, l).R,
                            input.GetPixel(i, l).G ^ key.GetPixel(i, l).G,
                            input.GetPixel(i, l).B ^ key.GetPixel(i, l).B
                        )
                    );
                }
            }
            return outP;

        }
        static Bitmap coolImage()
        {
            Bitmap outP = new Bitmap(1000, 1000);
            double colA = ((255) / outP.Width);
            for (int i = 0; i < outP.Width; i++)
            {
                for (int l = 0; l < outP.Width; l++)
                {
                    outP.SetPixel(i, l, Color.FromArgb(100, (int)(colA * l), 50, (int)(colA * i)));
                }
            }
            return outP;

        }
        static void Main(string[] args)
        {
            string imageName = "stan_anna.jpg";
            string filename = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop), imageName);

            Bitmap bitmap = (Bitmap)Image.FromFile(filename);

            Bitmap key = makeKey(bitmap);

            Bitmap encrypted = Encrypt(bitmap, key);

            Bitmap decrypted = Encrypt(encrypted, key);

            key.Save("key");
            encrypted.Save("encrypted");
            decrypted.Save("decrypted");
            Bitmap cool = coolImage();
            cool.Save("cool");
            // Bitmap key2 = hideKey(encrypted);
            // Bitmap encrypted2 = hide(bitmap,key2);
            // Bitmap uncrypted2 = hide(encrypted2,key2);
            // encrypted2.Save("encrypted");
            //// uncrypted2.Save("decrypted");
            // key2.Save("key2");
        }
    }
}
