namespace Detection_of_the_contours_of_objects_in_the_picture.Processing
{
    public enum DisplayMode
    {
        Rgb,
        BlackAndWhite,
        GrayScale
    }

    public sealed class ContourDetectionOptions
    {
        public float LowerBrightnessLimit { get; }
        public float UpperBrightnessLimit { get; }
        public DisplayMode Mode { get; }
        public bool InvertEdgeColor { get; }

        public ContourDetectionOptions(
            float lowerBrightnessLimit,
            float upperBrightnessLimit,
            DisplayMode mode,
            bool invertEdgeColor)
        {
            LowerBrightnessLimit = lowerBrightnessLimit;
            UpperBrightnessLimit = upperBrightnessLimit;
            Mode = mode;
            InvertEdgeColor = invertEdgeColor;
        }
    }
}