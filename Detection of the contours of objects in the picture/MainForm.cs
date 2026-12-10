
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Detection_of_the_contours_of_objects_in_the_picture
{
    public partial class MainForm : Form
    {
        #region - Pixel Filter Structs (Zero-Overhead Generics) -

        private interface IPixelFilter
        {
            void Apply(float mfd, float lowerLimit, float upperLimit, byte lowVal, byte highVal,
                       byte[] src, byte[] dst, int bIdx);
        }

        private struct RgbFilter : IPixelFilter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Apply(float mfd, float lowerLimit, float upperLimit, byte lowVal, byte highVal,
                              byte[] src, byte[] dst, int bIdx)
            {
                if (mfd < lowerLimit)
                {
                    dst[bIdx] = lowVal;
                    dst[bIdx + 1] = lowVal;
                    dst[bIdx + 2] = lowVal;
                }
                else if (mfd > upperLimit)
                {
                    dst[bIdx] = highVal;
                    dst[bIdx + 1] = highVal;
                    dst[bIdx + 2] = highVal;
                }
                else
                {
                    dst[bIdx] = src[bIdx];
                    dst[bIdx + 1] = src[bIdx + 1];
                    dst[bIdx + 2] = src[bIdx + 2];
                }
            }
        }

        private struct BlackWhiteFilter : IPixelFilter
        {
            private readonly bool _invertEdge;

            public BlackWhiteFilter(bool invertEdge)
            {
                _invertEdge = invertEdge;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Apply(float mfd, float lowerLimit, float upperLimit, byte lowVal, byte highVal,
                              byte[] src, byte[] dst, int bIdx)
            {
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
                    b = src[bIdx];
                    g = src[bIdx + 1];
                    r = src[bIdx + 2];
                }

                byte finalVal;
                if (_invertEdge)
                    finalVal = (r < 255 || g < 255 || b < 255) ? (byte)0 : (byte)255;
                else
                    finalVal = (r > 0 || g > 0 || b > 0) ? (byte)255 : (byte)0;

                dst[bIdx] = finalVal;
                dst[bIdx + 1] = finalVal;
                dst[bIdx + 2] = finalVal;
            }
        }

        private struct GrayScaleFilter : IPixelFilter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Apply(float mfd, float lowerLimit, float upperLimit, byte lowVal, byte highVal,
                              byte[] src, byte[] dst, int bIdx)
            {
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
                    gray = (byte)((0.299 * src[bIdx + 2]) +
                                  (0.587 * src[bIdx + 1]) +
                                  (0.114 * src[bIdx]));
                }

                dst[bIdx] = gray;
                dst[bIdx + 1] = gray;
                dst[bIdx + 2] = gray;
            }
        }

        #endregion

        #region - Declaration of global variables -

        private Bitmap Original_image;
        private Bitmap _resultBitmap;
        private const PixelFormat Allowed_RGB_pixel_format = PixelFormat.Format24bppRgb;

        // Tajmer za sprečavanje nagomilavanja poziva pri brzom pomeranju klizača
        private Timer _debounceTimer;

        private byte[] _originalBytes;
        private byte[] _resultBytes;
        private float[] _brightness;
        private int _imageWidth;
        private int _imageHeight;
        private int _stride;
        private int _totalBytes;

        #endregion

        public MainForm()
        {
            InitializeComponent();

            // Inicijalizacija debounce tajmera (30 ms daje glatko osvežavanje bez gušenja UI niti)
            _debounceTimer = new Timer();
            _debounceTimer.Interval = 30;
            _debounceTimer.Tick += DebounceTimer_Tick;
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

            _debounceTimer.Stop();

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
            _brightness = new float[_imageWidth * _imageHeight];

            Marshal.Copy(bmpData.Scan0, _originalBytes, 0, _totalBytes);
            Original_image.UnlockBits(bmpData);

            Buffer.BlockCopy(_originalBytes, 0, _resultBytes, 0, _totalBytes);

            if (_resultBitmap != null)
            {
                _resultBitmap.Dispose();
            }
            _resultBitmap = new Bitmap(_imageWidth, _imageHeight, Allowed_RGB_pixel_format);

            // Kopiranje DPI rezolucije i EXIF metapodataka (uključujući orijentaciju slike)
            _resultBitmap.SetResolution(Original_image.HorizontalResolution, Original_image.VerticalResolution);
            foreach (PropertyItem prop in Original_image.PropertyItems)
            {
                _resultBitmap.SetPropertyItem(prop);
            }

            Image_2.Image = _resultBitmap;

            // Izračunavanje osvetljenosti identično metodi Color.GetBrightness()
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

                    _brightness[rowPixelOffset + x] = (max + min) / 510.0f;
                }
            });
        }

        private void Start_Contour_Detection()
        {
            if (_originalBytes == null || _resultBitmap == null)
                return;

            float lowerLimit = (float)Lower_Brightness_Limit.Value;
            float upperLimit = (float)Upper_Brightness_Limit.Value;

            bool invertEdge = Invert_Edge_Color.Checked;
            byte lowVal = invertEdge ? (byte)255 : (byte)0;
            byte highVal = invertEdge ? (byte)0 : (byte)255;

            if (Black_White.Checked)
            {
                ProcessImage(new BlackWhiteFilter(invertEdge), lowerLimit, upperLimit, lowVal, highVal);
            }
            else if (Gray_Scale.Checked)
            {
                ProcessImage(new GrayScaleFilter(), lowerLimit, upperLimit, lowVal, highVal);
            }
            else
            {
                ProcessImage(new RgbFilter(), lowerLimit, upperLimit, lowVal, highVal);
            }

            Rectangle rect = new Rectangle(0, 0, _imageWidth, _imageHeight);
            BitmapData bmpData = _resultBitmap.LockBits(rect, ImageLockMode.WriteOnly, Allowed_RGB_pixel_format);

            Marshal.Copy(_resultBytes, 0, bmpData.Scan0, _totalBytes);
            _resultBitmap.UnlockBits(bmpData);

            Image_2.Invalidate();
        }

        private void ProcessImage<TFilter>(TFilter filter, float lowerLimit, float upperLimit, byte lowVal, byte highVal)
            where TFilter : struct, IPixelFilter
        {
            int width = _imageWidth;
            int widthMinus1 = width - 1;
            int heightMinus1 = _imageHeight - 1;
            int stride = _stride;

            float[] brightness = _brightness;
            byte[] orig = _originalBytes;
            byte[] dest = _resultBytes;

            Parallel.For(1, heightMinus1, y =>
            {
                int rowOffset = y * width;
                int prevRowOffset = rowOffset - width;
                int nextRowOffset = rowOffset + width;
                int bIdx = (y * stride) + 3;

                for (int x = 1; x < widthMinus1; x++)
                {
                    float d1 = brightness[prevRowOffset + x - 1] - brightness[nextRowOffset + x + 1];
                    if (d1 < 0f)
                        d1 = -d1;

                    float d2 = brightness[nextRowOffset + x - 1] - brightness[prevRowOffset + x + 1];
                    if (d2 < 0f)
                        d2 = -d2;
                    if (d2 > d1)
                        d1 = d2;

                    float d3 = brightness[nextRowOffset + x] - brightness[prevRowOffset + x];
                    if (d3 < 0f)
                        d3 = -d3;
                    if (d3 > d1)
                        d1 = d3;

                    float d4 = brightness[rowOffset + x - 1] - brightness[rowOffset + x + 1];
                    if (d4 < 0f)
                        d4 = -d4;
                    if (d4 > d1)
                        d1 = d4;

                    filter.Apply(d1, lowerLimit, upperLimit, lowVal, highVal, orig, dest, bIdx);

                    bIdx += 3;
                }
            });
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_debounceTimer != null)
            {
                _debounceTimer.Stop();
                _debounceTimer.Dispose();
            }
            if (_resultBitmap != null)
                _resultBitmap.Dispose();
            if (Original_image != null)
                Original_image.Dispose();
            base.OnFormClosed(e);
        }

        #endregion

        #region - Event process, part of program -

        private void DebounceTimer_Tick(object sender, EventArgs e)
        {
            _debounceTimer.Stop();

            if (Original_image != null)
            {
                Start_Contour_Detection();
            }
        }

        private void Schedule_Image_Processing()
        {
            if (Original_image == null)
                return;

            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void Process_Image_Immediate()
        {
            _debounceTimer.Stop();

            if (Original_image != null)
            {
                Start_Contour_Detection();
            }
        }

        private void Invert_Edge_Color_CheckedChanged(object sender, EventArgs e)
        {
            Process_Image_Immediate();
        }

        private void RGB_CheckedChanged(object sender, EventArgs e)
        {
            if (RGB.Checked)
                Process_Image_Immediate();
        }

        private void Black_White_CheckedChanged(object sender, EventArgs e)
        {
            if (Black_White.Checked)
                Process_Image_Immediate();
        }

        private void Gray_Scale_CheckedChanged(object sender, EventArgs e)
        {
            if (Gray_Scale.Checked)
                Process_Image_Immediate();
        }

        private void Lower_Brightness_Limit_ValueChanged(object sender, EventArgs e)
        {
            Schedule_Image_Processing();
        }

        private void Upper_Brightness_Limit_ValueChanged(object sender, EventArgs e)
        {
            Schedule_Image_Processing();
        }

        #endregion

        private void MainForm_Load(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        private void ArrangeControls()
        {
            if (this.WindowState == FormWindowState.Minimized)
                return;

            int margin = 12;          // Spoljašnja margina od ivica forme
            int centerGap = 24;       // Razmak između leve i desne polovine
            int verticalGap = 8;      // Razmak između slika i donjih GroupBox-ova
            int groupBoxHeight = Избор_Одступања_Осветљења.Height; // Zadržava postojeću visinu donjih boksova

            int clientW = this.ClientSize.Width;
            int clientH = this.ClientSize.Height;

            // Tačno 50% raspoložive širine za svaku stranu
            int halfWidth = (clientW - (2 * margin) - centerGap) / 2;
            if (halfWidth < 100)
                return;

            int picHeight = clientH - (2 * margin) - verticalGap - groupBoxHeight;
            if (picHeight < 100)
                return;

            int leftX = margin;
            int rightX = margin + halfWidth + centerGap;
            int groupBoxY = margin + picHeight + verticalGap;

            // 1. Pozicioniranje oba PictureBox-a (50% / 50%)
            Image_1.SetBounds(leftX, margin, halfWidth, picHeight);
            Image_2.SetBounds(rightX, margin, halfWidth, picHeight);

            // 2. Pozicioniranje oba donja GroupBox-a (50% / 50%)
            Избор_Одступања_Осветљења.SetBounds(leftX, groupBoxY, halfWidth, groupBoxHeight);
            Избор_Врсте_Приказа.SetBounds(rightX, groupBoxY, halfWidth, groupBoxHeight);

            // 3. Centriranje unutrašnjih kontrola unutar oba GroupBox-a
            CenterChildrenHorizontally(Избор_Одступања_Осветљења);
            CenterChildrenHorizontally(Избор_Врсте_Приказа);
        }

        private void CenterChildrenHorizontally(System.Windows.Forms.GroupBox box)
        {
            if (box.Controls.Count == 0)
                return;

            int minLeft = int.MaxValue;
            int maxRight = int.MinValue;

            foreach (Control c in box.Controls)
            {
                if (c.Left < minLeft)
                    minLeft = c.Left;
                if (c.Right > maxRight)
                    maxRight = c.Right;
            }

            int contentWidth = maxRight - minLeft;
            int targetLeft = (box.ClientSize.Width - contentWidth) / 2;
            int deltaX = targetLeft - minLeft;

            if (deltaX != 0)
            {
                foreach (Control c in box.Controls)
                {
                    c.Left += deltaX;
                }
            }
        }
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
