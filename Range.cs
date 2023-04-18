namespace ReImagine
{
    public class Range<T>
    {
        public T min { get; set; }
        public T max { get; set; }
        public Range(T min, T max)
        {
            this.min = min;
            this.max = max;
        }
    }
}