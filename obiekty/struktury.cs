namespace ReImagine.Obiekty
{
    /// <summary>
    /// wartości skrajne przedziału min max
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="min"></param>
    /// <param name="max"></param>
    public struct Range<T>(T min, T max)
    {
        public T Min { get; set; } = min;
        public T Max { get; set; } = max;
    }
    /// <summary>
    /// dla trzymania rzeczy takich jak rozdzielczość itp , generalnie wartości bez przecinków
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public struct IntegralPoint(int x, int y)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
    }
}