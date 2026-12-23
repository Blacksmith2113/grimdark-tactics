public static class TableScale
{
    const int PixelsPerInch = 64;
    const float MilimitersPerInch = 25.4f;

    static float ConvertMilimetersToPixels(float baseSize)
    {
        return baseSize / MilimitersPerInch;
    }
}