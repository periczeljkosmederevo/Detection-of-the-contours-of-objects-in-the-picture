using System.Runtime.CompilerServices;

namespace Detection_of_the_contours_of_objects_in_the_picture.Processing
{
    public interface IPixelFilter
    {
        void Apply(float mfd, float lowerLimit, float upperLimit, byte lowVal, byte highVal,
                   byte[] src, byte[] dst, int bIdx);
    }

    public struct RgbFilter : IPixelFilter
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

    public struct BlackWhiteFilter : IPixelFilter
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

    public struct GrayScaleFilter : IPixelFilter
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
}