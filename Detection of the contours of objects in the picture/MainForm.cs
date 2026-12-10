
/******************************************************************************************************
 * Program name    : Detection of the contours of objects in the picture                              *
 * Program version : 1.0                                                                              *
 * Created in      : IDE SharpDevelop ver. 4.4                                                        *
 * Code autor      : Perić Željko                                                                     *
 * Code language   : C#, вер. 4.0                                                                     *
 * Date            : 17.04.2015 - 03.05.2015                                                          *
 *                                                                                                    *
 *                                                                                                    *
 * Program description : Program detects contours (edges) of objects a image                         *
 *                       saved at JPЕG or BMP standard 24 bits RGB format.                            *
 *                                                                                                    *
 * 			Detection of edge points is performed by algorithm which represents a variation of        *
 * 			"Difference Edge Detection" algorithm shown at Code Project site by                       *
 * 			author Christian Graus, software developer, Australia.                                    *
 *          ( http://www.codeproject.com/Members/ChristianGraus )                                     *
 *                                                                                                    *
 *          This algorithm is based on the assumption that the contour (edge) of the object           *
 *          at the image is noticeable with the naked eye if there is a significant difference        *
 *          between the color of pairs of opposing pixels positioned directly around the              *
 *          observed point that belongs to the edge of object. This refers to the pairs               *
 *          of points which can form the straight line that passes through the observed point.        *
 *                                                                                                    *
 *                   0 0 0   0 1 0   1 0 0   0 0 1   2 - observed point                               *
 *                   1 2 1   0 2 0   0 2 0   0 2 0   1 - a pair of opposing points                    *
 *                   0 0 0   0 1 0   0 0 1   1 0 0                                                    *
 *                                                                                                    *
 *          In the essence, we must find the maximum value of color differences,                      *
 *          for four pairs of oposing points and if this value is different from                      *
 *          the pre-defined, we assign a different value for the color to the observed point.         *
 *          At the resulting picture this point becomes edge point. At the link below,                *
 *          You can view the implementation of the algorithm in C # programming language,             *
 *          showing excellent results in detecting edges of objects in the image,                     *
 *          as well as several different algorithms for the same purposes.                            *
 *  ( http://www.codeproject.com/Articles/2056/Image-Processing-for-Dummies-with-C-and-GDI-Part )     *
 *                                                                                                    *
 *          A variation of the previous algorithm consists in the fact that instead of color values,  *
 *          we observe brightness value of pairs of opposing points in the image. If the maximum      *
 *          value for the brightness difference of pairs of opposing points is less than the lower    *
 *          limit of the brightness , point is changing its base color to Black, and if it is greater *
 *          than the value of the upper limit of brightness point changes its base color to White.    *
 *                                                                                                    *
 *                 Program controls :                                                                 *
 *                                                                                                    *
 *                 - Click on the original image will open a dialog to load a new image               *
 *                 - Click on the resulting image will open a dialog to save a result image           *
 *                 - Changing the limit values for brightness of points, automatically starts         *
 *                   New processing of the original image                                             *
 *                 - Changing the type of display of the processed image, automatically starts        *
 *                   New processing of the original image                                             *
 *                                                                                                    *
 *                                                                                                    *
 *                                                                              All the best,         *
 *                                                                              Author                *
 *                                                                                                    *
 ******************************************************************************************************/

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Detection_of_the_contours_of_objects_in_the_picture
{
    public partial class MainForm : Form
    {
        #region - Declaration of global variables -

        private Bitmap Original_image;
        private Bitmap _resultBitmap;
        private const PixelFormat Allowed_RGB_pixel_format = PixelFormat.Format24bppRgb;

        // Keširani podaci originalne slike (računaju se samo jednom pri učitavanju)
        private byte[] _originalBytes;
        private byte[] _resultBytes;
        private ushort[] _brightness;
        private int _imageWidth;
        private int _imageHeight;
        private int _stride;
        private int _totalBytes;

        #endregion

        public MainForm()
        {
            InitializeComponent();
        }

        #region - Input-Output part of the program -

        private void Image_1_Click(object sender, EventArgs e)
        {
            if (Load_Image_Dialog.ShowDialog() != DialogResult.OK)
                return;

            string ext = Path.GetExtension(Load_Image_Dialog.FileName).ToUpperInvariant();
            if (ext != ".BMP" && ext != ".JPG" && ext != ".JPEG")
            {
                MessageBox.Show("You have selected a document whose format does not match the supported formats (JPEG or BMP).",
                                "Error!",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
                return;
            }

            Bitmap loadedBmp = new Bitmap(Load_Image_Dialog.FileName);

            if (loadedBmp.PixelFormat != Allowed_RGB_pixel_format)
            {
                loadedBmp.Dispose();
                MessageBox.Show("Image must be in 24-bit RGB format.",
                                "Error!",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
                return;
            }

            if (Original_image != null)
            {
                Original_image.Dispose();
            }

            Original_image = loadedBmp;
            Image_1.Image = Original_image;

            Prepare_Image_Cache();
            Start_Contour_Detection();
        }

        private void Image_2_Click(object sender, EventArgs e)
        {
            if (Image_2.Image == null)
                return;

            while (true)
            {
                if (Save_Image_Dialog.ShowDialog() != DialogResult.OK)
                    break;

                if (string.Equals(Save_Image_Dialog.FileName, Load_Image_Dialog.FileName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("You have selected a document that is currently in use\nand it is not possible to overwrite it.",
                                    "Error!",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Exclamation);
                    continue;
                }

                string ext = Path.GetExtension(Save_Image_Dialog.FileName).ToUpperInvariant();
                if (ext == ".BMP")
                {
                    Image_2.Image.Save(Save_Image_Dialog.FileName, ImageFormat.Bmp);
                    break;
                }
                else if (ext == ".JPG" || ext == ".JPEG")
                {
                    Image_2.Image.Save(Save_Image_Dialog.FileName, ImageFormat.Jpeg);
                    break;
                }
                else
                {
                    MessageBox.Show("You have selected a document whose format does not match the supported formats (JPEG or BMP).",
                                    "Error!",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Exclamation);
                }
            }
        }

        #endregion

        #region - Main part of program -

        /// <summary>
        /// Jednokratno učitava bajtove slike, priprema stalni izlazni Bitmap i računa celobrojnu osvetljenost (0..510).
        /// </summary>
        private void Prepare_Image_Cache()
        {
            _imageWidth = Original_image.Width;
            _imageHeight = Original_image.Height;

            Rectangle rect = new Rectangle(0, 0, _imageWidth, _imageHeight);
            BitmapData bmpData = Original_image.LockBits(rect, ImageLockMode.ReadOnly, Allowed_RGB_pixel_format);

            _stride = bmpData.Stride;
            _totalBytes = _stride * _imageHeight;

            _originalBytes = new byte[_totalBytes];
            _resultBytes = new byte[_totalBytes];
            _brightness = new ushort[_imageWidth * _imageHeight];

            Marshal.Copy(bmpData.Scan0, _originalBytes, 0, _totalBytes);
            Original_image.UnlockBits(bmpData);

            // Kopiranje rubnih piksela (1px okvir) u _resultBytes samo jednom pri učitavanju slike
            Buffer.BlockCopy(_originalBytes, 0, _resultBytes, 0, _totalBytes);

            // Kreiranje jednog stalnog izlaznog Bitmap-a umesto alokacije pri svakoj promeni
            if (_resultBitmap != null)
            {
                _resultBitmap.Dispose();
            }
            _resultBitmap = new Bitmap(_imageWidth, _imageHeight, Allowed_RGB_pixel_format);
            Image_2.Image = _resultBitmap;

            // Paralelno izračunavanje osvetljenosti u opsegu 0..510 (2 bajta po pikselu)
            Parallel.For(0, _imageHeight, y =>
            {
                int rowByteOffset = y * _stride;
                int rowPixelOffset = y * _imageWidth;

                for (int x = 0; x < _imageWidth; x++)
                {
                    int bIdx = rowByteOffset + (x * 3);
                    byte b = _originalBytes[bIdx];
                    byte g = _originalBytes[bIdx + 1];
                    byte r = _originalBytes[bIdx + 2];

                    byte max = r > g ? (r > b ? r : b) : (g > b ? g : b);
                    byte min = r < g ? (r < b ? r : b) : (g < b ? g : b);

                    _brightness[rowPixelOffset + x] = (ushort)(max + min);
                }
            });
        }

        private void Start_Contour_Detection()
        {
            if (_originalBytes == null || _resultBitmap == null)
                return;

            // Skaliranje pragova na opseg 0..510
            int lowerLimit = (int)((float)Lower_Brightness_Limit.Value * 510.0f);
            int upperLimit = (int)((float)Upper_Brightness_Limit.Value * 510.0f);

            bool invertEdge = Invert_Edge_Color.Checked;
            byte lowVal = invertEdge ? (byte)255 : (byte)0;
            byte highVal = invertEdge ? (byte)0 : (byte)255;

            // Izbor specijalizovane petlje van Parallel.For (eliminisani if uslovi unutar petlje)
            if (Black_White.Checked)
            {
                Process_BlackWhite(lowerLimit, upperLimit, invertEdge, lowVal, highVal);
            }
            else if (Gray_Scale.Checked)
            {
                Process_GrayScale(lowerLimit, upperLimit, lowVal, highVal);
            }
            else
            {
                Process_RGB(lowerLimit, upperLimit, lowVal, highVal);
            }

            // Upis u već postojeći Bitmap i osvežavanje prikaza bez nove GDI+ alokacije
            Rectangle rect = new Rectangle(0, 0, _imageWidth, _imageHeight);
            BitmapData bmpData = _resultBitmap.LockBits(rect, ImageLockMode.WriteOnly, Allowed_RGB_pixel_format);

            Marshal.Copy(_resultBytes, 0, bmpData.Scan0, _totalBytes);
            _resultBitmap.UnlockBits(bmpData);

            Image_2.Invalidate();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int ComputeMaxDiff(int prevRowOffset, int rowOffset, int nextRowOffset, int x)
        {
            int d1 = _brightness[prevRowOffset + x - 1] - _brightness[nextRowOffset + x + 1];
            if (d1 < 0)
                d1 = -d1;

            int d2 = _brightness[nextRowOffset + x - 1] - _brightness[prevRowOffset + x + 1];
            if (d2 < 0)
                d2 = -d2;
            if (d2 > d1)
                d1 = d2;

            int d3 = _brightness[nextRowOffset + x] - _brightness[prevRowOffset + x];
            if (d3 < 0)
                d3 = -d3;
            if (d3 > d1)
                d1 = d3;

            int d4 = _brightness[rowOffset + x - 1] - _brightness[rowOffset + x + 1];
            if (d4 < 0)
                d4 = -d4;
            if (d4 > d1)
                d1 = d4;

            return d1;
        }

        private void Process_RGB(int lowerLimit, int upperLimit, byte lowVal, byte highVal)
        {
            int widthMinus1 = _imageWidth - 1;
            int heightMinus1 = _imageHeight - 1;

            Parallel.For(1, heightMinus1, y =>
            {
                int rowOffset = y * _imageWidth;
                int prevRowOffset = rowOffset - _imageWidth;
                int nextRowOffset = rowOffset + _imageWidth;
                int bIdx = (y * _stride) + 3;

                for (int x = 1; x < widthMinus1; x++)
                {
                    int mfd = ComputeMaxDiff(prevRowOffset, rowOffset, nextRowOffset, x);

                    if (mfd < lowerLimit)
                    {
                        _resultBytes[bIdx] = lowVal;
                        _resultBytes[bIdx + 1] = lowVal;
                        _resultBytes[bIdx + 2] = lowVal;
                    }
                    else if (mfd > upperLimit)
                    {
                        _resultBytes[bIdx] = highVal;
                        _resultBytes[bIdx + 1] = highVal;
                        _resultBytes[bIdx + 2] = highVal;
                    }
                    else
                    {
                        _resultBytes[bIdx] = _originalBytes[bIdx];
                        _resultBytes[bIdx + 1] = _originalBytes[bIdx + 1];
                        _resultBytes[bIdx + 2] = _originalBytes[bIdx + 2];
                    }

                    bIdx += 3;
                }
            });
        }

        private void Process_BlackWhite(int lowerLimit, int upperLimit, bool invertEdge, byte lowVal, byte highVal)
        {
            int widthMinus1 = _imageWidth - 1;
            int heightMinus1 = _imageHeight - 1;

            Parallel.For(1, heightMinus1, y =>
            {
                int rowOffset = y * _imageWidth;
                int prevRowOffset = rowOffset - _imageWidth;
                int nextRowOffset = rowOffset + _imageWidth;
                int bIdx = (y * _stride) + 3;

                for (int x = 1; x < widthMinus1; x++)
                {
                    int mfd = ComputeMaxDiff(prevRowOffset, rowOffset, nextRowOffset, x);
                    byte r, g, b;

                    if (mfd < lowerLimit)
                    {
                        r = g = b = lowVal;
                    }
                    else if (mfd > upperLimit)
                    {
                        r = g = b = highVal;
                    }
                    else
                    {
                        b = _originalBytes[bIdx];
                        g = _originalBytes[bIdx + 1];
                        r = _originalBytes[bIdx + 2];
                    }

                    byte finalVal;
                    if (invertEdge)
                        finalVal = (r < 255 || g < 255 || b < 255) ? (byte)0 : (byte)255;
                    else
                        finalVal = (r > 0 || g > 0 || b > 0) ? (byte)255 : (byte)0;

                    _resultBytes[bIdx] = finalVal;
                    _resultBytes[bIdx + 1] = finalVal;
                    _resultBytes[bIdx + 2] = finalVal;

                    bIdx += 3;
                }
            });
        }

        private void Process_GrayScale(int lowerLimit, int upperLimit, byte lowVal, byte highVal)
        {
            int widthMinus1 = _imageWidth - 1;
            int heightMinus1 = _imageHeight - 1;

            Parallel.For(1, heightMinus1, y =>
            {
                int rowOffset = y * _imageWidth;
                int prevRowOffset = rowOffset - _imageWidth;
                int nextRowOffset = rowOffset + _imageWidth;
                int bIdx = (y * _stride) + 3;

                for (int x = 1; x < widthMinus1; x++)
                {
                    int mfd = ComputeMaxDiff(prevRowOffset, rowOffset, nextRowOffset, x);
                    byte gray;

                    if (mfd < lowerLimit)
                    {
                        gray = lowVal;
                    }
                    else if (mfd > upperLimit)
                    {
                        gray = highVal;
                    }
                    else
                    {
                        gray = (byte)((0.299 * _originalBytes[bIdx + 2]) +
                                      (0.587 * _originalBytes[bIdx + 1]) +
                                      (0.114 * _originalBytes[bIdx]));
                    }

                    _resultBytes[bIdx] = gray;
                    _resultBytes[bIdx + 1] = gray;
                    _resultBytes[bIdx + 2] = gray;

                    bIdx += 3;
                }
            });
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_resultBitmap != null)
                _resultBitmap.Dispose();
            if (Original_image != null)
                Original_image.Dispose();
            base.OnFormClosed(e);
        }

        #endregion

        #region - Event process, part of program -

        private void Process_Image()
        {
            if (Original_image != null)
                Start_Contour_Detection();
        }

        private void Invert_Edge_Color_CheckedChanged(object sender, EventArgs e)
        {
            Process_Image();
        }

        private void RGB_CheckedChanged(object sender, EventArgs e)
        {
            if (RGB.Checked)
                Process_Image();
        }

        private void Black_White_CheckedChanged(object sender, EventArgs e)
        {
            if (Black_White.Checked)
                Process_Image();
        }

        private void Gray_Scale_CheckedChanged(object sender, EventArgs e)
        {
            if (Gray_Scale.Checked)
                Process_Image();
        }

        private void Lower_Brightness_Limit_ValueChanged(object sender, EventArgs e)
        {
            Process_Image();
        }

        private void Upper_Brightness_Limit_ValueChanged(object sender, EventArgs e)
        {
            Process_Image();
        }

        #endregion
    }
}
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright 2015 , Perić Željko                                        *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/

/************************************
 * List Of Revisions                *
 ************************************
 *                                  *
 *                                  *
 *                                  *
 ************************************/
