using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Detection_of_the_contours_of_objects_in_the_picture.IO
{
    public sealed class ImageFileService
    {
        private static readonly string[] SupportedLoadExtensions =
        {
            ".BMP", ".JPG", ".JPEG", ".PNG", ".GIF", ".TIF", ".TIFF"
        };

        public bool IsSupportedExtension(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            string ext = Path.GetExtension(filePath).ToUpperInvariant();
            for (int i = 0; i < SupportedLoadExtensions.Length; i++)
            {
                if (SupportedLoadExtensions[i] == ext)
                    return true;
            }
            return false;
        }

        public Bitmap Load24BitRgbBitmap(string filePath)
        {
            if (!IsSupportedExtension(filePath))
                throw new NotSupportedException("Selected file format is not supported. Supported formats: JPEG, PNG, BMP, GIF, TIFF.");

            using (Bitmap rawBitmap = new Bitmap(filePath))
            {
                // Ako je slika već u 24-bit RGB formatu, samo je kloniramo (zadržava EXIF i DPI)
                if (rawBitmap.PixelFormat == PixelFormat.Format24bppRgb)
                {
                    return (Bitmap)rawBitmap.Clone();
                }

                // Konverzija 32-bit RGBA, 8-bit indeksiranih i drugih formata u 24-bit RGB
                Bitmap convertedBmp = new Bitmap(rawBitmap.Width, rawBitmap.Height, PixelFormat.Format24bppRgb);
                convertedBmp.SetResolution(rawBitmap.HorizontalResolution, rawBitmap.VerticalResolution);

                foreach (PropertyItem prop in rawBitmap.PropertyItems)
                {
                    convertedBmp.SetPropertyItem(prop);
                }

                using (Graphics g = Graphics.FromImage(convertedBmp))
                {
                    // Bela pozadina za providne PNG / GIF slike
                    g.Clear(Color.White);
                    g.CompositingMode = CompositingMode.SourceOver;
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;

                    g.DrawImage(rawBitmap, 0, 0, rawBitmap.Width, rawBitmap.Height);
                }

                return convertedBmp;
            }
        }

        public void SaveImage(Image image, string filePath)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));

            string ext = Path.GetExtension(filePath).ToUpperInvariant();
            switch (ext)
            {
                case ".BMP":
                    image.Save(filePath, ImageFormat.Bmp);
                    break;
                case ".JPG":
                case ".JPEG":
                    image.Save(filePath, ImageFormat.Jpeg);
                    break;
                case ".PNG":
                    image.Save(filePath, ImageFormat.Png);
                    break;
                case ".GIF":
                    image.Save(filePath, ImageFormat.Gif);
                    break;
                case ".TIF":
                case ".TIFF":
                    image.Save(filePath, ImageFormat.Tiff);
                    break;
                default:
                    throw new NotSupportedException("Selected save format is not supported. Supported formats: JPEG, PNG, BMP, GIF, TIFF.");
            }
        }
    }
}