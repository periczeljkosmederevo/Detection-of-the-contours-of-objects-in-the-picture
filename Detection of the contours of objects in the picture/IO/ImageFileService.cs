using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Detection_of_the_contours_of_objects_in_the_picture.IO
{
    public sealed class ImageFileService
    {
        public bool IsSupportedExtension(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            string ext = Path.GetExtension(filePath).ToUpperInvariant();
            return ext == ".BMP" || ext == ".JPG" || ext == ".JPEG";
        }

        public Bitmap Load24BitRgbBitmap(string filePath)
        {
            if (!IsSupportedExtension(filePath))
                throw new NotSupportedException("You have selected a document whose format does not match the supported formats (JPEG or BMP).");

            Bitmap loadedBmp = new Bitmap(filePath);
            if (loadedBmp.PixelFormat != PixelFormat.Format24bppRgb)
            {
                loadedBmp.Dispose();
                throw new InvalidOperationException("Image must be in 24-bit RGB format.");
            }

            return loadedBmp;
        }

        public void SaveImage(Image image, string filePath)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));

            string ext = Path.GetExtension(filePath).ToUpperInvariant();
            if (ext == ".BMP")
            {
                image.Save(filePath, ImageFormat.Bmp);
            }
            else if (ext == ".JPG" || ext == ".JPEG")
            {
                image.Save(filePath, ImageFormat.Jpeg);
            }
            else
            {
                throw new NotSupportedException("You have selected a document whose format does not match the supported formats (JPEG or BMP).");
            }
        }
    }
}