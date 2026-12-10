using System;
using System.Drawing;

namespace Detection_of_the_contours_of_objects_in_the_picture.Processing
{
    public interface IContourDetector : IDisposable
    {
        bool HasImage { get; }
        Bitmap ResultBitmap { get; }
        void LoadSourceImage(Bitmap source);
        Bitmap DetectContours(ContourDetectionOptions options);
    }
}