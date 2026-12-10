using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ClinicManagementSystem.Helpers
{
    // Profile picture helpers. Pictures are cropped to a square, resized to 256 x 256 and saved as JPEG,
    // so the database never holds big photos.
    public static class ImageHelper
    {
        private const int OutputSize = 256;
        private const long MaxFileBytes = 5 * 1024 * 1024; // 5 MB

        // Opens a file dialog. Returns the ready-to-save picture bytes, or null if cancelled / not usable.
        public static byte[]? ChoosePicture(IWin32Window? owner)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a profile picture";
                dialog.Filter = "Pictures (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;

                if (dialog.ShowDialog(owner) != DialogResult.OK)
                    return null;

                try
                {
                    if (new FileInfo(dialog.FileName).Length > MaxFileBytes)
                    {
                        MessageBox.Show("That picture is too big. Please choose a file smaller than 5 MB.", "Profile Picture");
                        return null;
                    }

                    return ToProfileJpeg(File.ReadAllBytes(dialog.FileName));
                }
                catch (Exception)
                {
                    MessageBox.Show("That file could not be used as a picture. Please choose a JPG, PNG or BMP file.", "Profile Picture");
                    return null;
                }
            }
        }

        private static byte[] ToProfileJpeg(byte[] raw)
        {
            using (MemoryStream input = new MemoryStream(raw))
            using (Image source = Image.FromStream(input))
            using (Bitmap result = new Bitmap(OutputSize, OutputSize))
            {
                // Crop the biggest centered square, then shrink it.
                int side = Math.Min(source.Width, source.Height);
                Rectangle crop = new Rectangle((source.Width - side) / 2, (source.Height - side) / 2, side, side);

                using (Graphics g = Graphics.FromImage(result))
                {
                    g.Clear(Color.White); // transparent PNGs become white instead of black
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(source, new Rectangle(0, 0, OutputSize, OutputSize), crop, GraphicsUnit.Pixel);
                }

                using (MemoryStream output = new MemoryStream())
                {
                    result.Save(output, ImageFormat.Jpeg);
                    return output.ToArray();
                }
            }
        }

        // Saved bytes -> Image. Falls back to the default avatar when there is no picture.
        public static Image FromBytes(byte[]? data)
        {
            if (data != null && data.Length > 0)
            {
                try
                {
                    using (MemoryStream stream = new MemoryStream(data))
                    using (Image loaded = Image.FromStream(stream))
                    {
                        return new Bitmap(loaded); // a copy, so the stream can be closed
                    }
                }
                catch (Exception)
                {
                    // bad data: use the default avatar below
                }
            }
            return CreateDefaultAvatar();
        }

        // Shows the picture (or the default avatar) in a PictureBox and frees the old image.
        public static void SetPicture(PictureBox box, byte[]? data)
        {
            Image? old = box.Image;
            box.Image = FromBytes(data);
            old?.Dispose();
        }

        // Simple gray-green "person" icon for users without a picture.
        public static Image CreateDefaultAvatar(int size = OutputSize)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (SolidBrush person = new SolidBrush(Color.FromArgb(120, 150, 130)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(220, 235, 224));

                float head = size * 0.36f;
                g.FillEllipse(person, (size - head) / 2f, size * 0.18f, head, head);

                float bodyW = size * 0.70f;
                g.FillEllipse(person, (size - bodyW) / 2f, size * 0.62f, bodyW, bodyW);
            }
            return bmp;
        }
    }
}
