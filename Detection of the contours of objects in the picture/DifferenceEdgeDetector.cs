using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Detection_of_the_contours_of_objects_in_the_picture.Processing
{
    public interface IContourDetector : IDisposable
    {
        bool HasImage { get; }
        Bitmap ResultBitmap { get; }
        void LoadSourceImage(Bitmap source);
        Bitmap DetectContours(ContourDetectionOptions options);
    }

    public sealed class DifferenceEdgeDetector : IContourDetector
    {
        private const PixelFormat RequiredFormat = PixelFormat.Format24bppRgb;

        private Bitmap _resultBitmap;
        private byte[] _originalBytes;
        private byte[] _resultBytes;
        private float[] _brightness;
        private int _width;
        private int _height;
        private int _stride;
        private int _totalBytes;

        public bool HasImage => _originalBytes != null && _resultBitmap != null;
        public Bitmap ResultBitmap => _resultBitmap;

        public void LoadSourceImage(Bitmap source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (source.PixelFormat != RequiredFormat)
                throw new ArgumentException("Image must be in 24-bit RGB format.", nameof(source));

            _width = source.Width;
            _height = source.Height;

            Rectangle rect = new Rectangle(0, 0, _width, _height);
            BitmapData bmpData = source.LockBits(rect, ImageLockMode.ReadOnly, RequiredFormat);

            _stride = bmpData.Stride;
            _totalBytes = _stride * _height;

            _originalBytes = new byte[_totalBytes];
            _resultBytes = new byte[_totalBytes];
            _brightness = new float[_width * _height];

            Marshal.Copy(bmpData.Scan0, _originalBytes, 0, _totalBytes);
            source.UnlockBits(bmpData);

            Buffer.BlockCopy(_originalBytes, 0, _resultBytes, 0, _totalBytes);

            if (_resultBitmap != null)
            {
                _resultBitmap.Dispose();
            }

            _resultBitmap = new Bitmap(_width, _height, RequiredFormat);
            _resultBitmap.SetResolution(source.HorizontalResolution, source.VerticalResolution);

            foreach (PropertyItem prop in source.PropertyItems)
            {
                _resultBitmap.SetPropertyItem(prop);
            }

            ComputeBrightnessCache();
        }

        private void ComputeBrightnessCache()
        {
            int width = _width;
            int height = _height;
            int stride = _stride;
            byte[] orig = _originalBytes;
            float[] brightness = _brightness;

            Parallel.For(0, height, y =>
            {
                int rowByteOffset = y * stride;
                int rowPixelOffset = y * width;

                for (int x = 0; x < width; x++)
                {
                    int bIdx = rowByteOffset + (x * 3);
                    byte b = orig[bIdx];
                    byte g = orig[bIdx + 1];
                    byte r = orig[bIdx + 2];

                    byte max = r > g ? (r > b ? r : b) : (g > b ? g : b);
                    byte min = r < g ? (r < b ? r : b) : (g < b ? g : b);

                    brightness[rowPixelOffset + x] = (max + min) / 510.0f;
                }
            });
        }

        public Bitmap DetectContours(ContourDetectionOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            if (!HasImage)
                return null;

            byte lowVal = options.InvertEdgeColor ? (byte)255 : (byte)0;
            byte highVal = options.InvertEdgeColor ? (byte)0 : (byte)255;

            switch (options.Mode)
            {
                case DisplayMode.BlackAndWhite:
                    ProcessPixels(new BlackWhiteFilter(options.InvertEdgeColor),
                                  options.LowerBrightnessLimit, options.UpperBrightnessLimit, lowVal, highVal);
                    break;

                case DisplayMode.GrayScale:
                    ProcessPixels(new GrayScaleFilter(),
                                  options.LowerBrightnessLimit, options.UpperBrightnessLimit, lowVal, highVal);
                    break;

                default:
                    ProcessPixels(new RgbFilter(),
                                  options.LowerBrightnessLimit, options.UpperBrightnessLimit, lowVal, highVal);
                    break;
            }

            Rectangle rect = new Rectangle(0, 0, _width, _height);
            BitmapData bmpData = _resultBitmap.LockBits(rect, ImageLockMode.WriteOnly, RequiredFormat);

            Marshal.Copy(_resultBytes, 0, bmpData.Scan0, _totalBytes);
            _resultBitmap.UnlockBits(bmpData);

            return _resultBitmap;
        }

        private void ProcessPixels<TFilter>(TFilter filter, float lowerLimit, float upperLimit, byte lowVal, byte highVal)
            where TFilter : struct, IPixelFilter
        {
            int width = _width;
            int widthMinus1 = width - 1;
            int heightMinus1 = _height - 1;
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

        public void Dispose()
        {
            if (_resultBitmap != null)
            {
                _resultBitmap.Dispose();
                _resultBitmap = null;
            }
            _originalBytes = null;
            _resultBytes = null;
            _brightness = null;
        }
    }
}