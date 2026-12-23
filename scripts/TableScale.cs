public static class TableScale
{
    const int PixelsPerInch = 64;
    const float MilimitersPerInch = 25.4f;

    static float MilimetersToPixels(float milimeters)
    {
        return (milimeters / MilimitersPerInch) * PixelsPerInch;
    }
}