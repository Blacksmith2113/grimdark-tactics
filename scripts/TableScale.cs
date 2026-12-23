public static class TableScale
{
	const int PixelsPerInch = 64;
	const float MillimitersPerInch = 25.4f;

	public static float MillimetersToPixels(float millimeters)
	{
		return (millimeters / MillimitersPerInch) * PixelsPerInch;
	}
}