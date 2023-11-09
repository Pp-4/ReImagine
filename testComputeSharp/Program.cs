using System;
using System.Linq;
using System.Xml;
using ComputeSharp;
namespace testComputeSharp
{   
    internal class Program
    {
        static void Main()
        {
            double[] array = Enumerable.Range(1, 100000).Select(static i => (double)i).ToArray();
            GraphicsDevice GPU = GraphicsDevice.GetDefault();
            using ReadWriteBuffer<double> gpuBuffer = GPU.AllocateReadWriteBuffer(array);

            Console.WriteLine($"GPU {GPU.Name}, liczba rdzeni: {GPU.ComputeUnits}");
            while (true) { GraphicsDevice.GetDefault().For(1000, new MultiplyByTwo(gpuBuffer)); }
            gpuBuffer.CopyTo(array);
            foreach (double value in array) Console.Write(value + ", ");
            Console.ReadKey();
        }
    }
}
[AutoConstructor]
internal partial struct MultiplyByTwo : IComputeShader
{
    private readonly ReadWriteBuffer<double> buffer;

    /// <inheritdoc/>
    public void Execute()
    {
        this.buffer[ThreadIds.X] *= this.buffer[ThreadIds.X];
    }

}
[AutoConstructor]
internal partial struct MandellBrott : IComputeShader {
    public void Execute() { 
    
    }
}