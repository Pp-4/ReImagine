using System;
using System.Drawing;
using System.Numerics;
using System.Windows.Media;
using MathNet.Numerics;

class Program
{
    static void Main(string[] args)
    {
        // Image dimensions
        int width = 800;
        int height = 800;

        // Set parameters
        double realMin = -2.5;
        double realMax = 1.0;
        double imagMin = -1.5;
        double imagMax = 1.5;
        int maxIterations = 1000;

        // User input expression
        string userInput = "z * z + c"; // Example user input expression

        // Create the image
        Bitmap image = new Bitmap(width, height, PixelFormat.Format24bppRgb);

        // Create the complex plane
        Complex[,] plane = CreateComplexPlane(width, height, realMin, realMax, imagMin, imagMax);

        // Iterate over each point in the complex plane
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Complex c = plane[x, y];

                // Evaluate the user input expression for the current point
                Complex z = EvaluateExpression(userInput, c);

                // Compute the number of iterations based on the magnitude of z
                int iterations = ComputeIterations(z, maxIterations);

                // Set the pixel color based on the number of iterations
                Color color = GetColor(iterations, maxIterations);
                image.SetPixel(x, y, color);
            }
        }

        // Save the image
        image.Save("customset.png");
    }

    static Complex EvaluateExpression(string expression, Complex c)
    {
        // Replace 'z' and 'c' placeholders in the expression with their values
        string evalExpression = expression.Replace("z", "x").Replace("c", c.ToString());

        // Evaluate the expression using Math.NET Numerics
        Complex result = Complex32.Parse(evalExpression);

        return result;
    }

    static int ComputeIterations(Complex z, int maxIterations)
    {
        int iterations = 0;

        while (Complex.Abs(z) < 2.0 && iterations < maxIterations)
        {
            z = z * z;
            iterations++;
        }

        return iterations;
    }

    static Color GetColor(int iterations, int maxIterations)
    {
        if (iterations == maxIterations)
            return Color.Black;

        double t = (double)iterations / maxIterations;
        int red = (int)(255 * t);
        int green = (int)(255 * (1 - t));
        int blue = (int)(255 * (1 - t));

        return Color.FromArgb(red, green, blue);
    }

    static Complex[,] CreateComplexPlane(int width, int height, double realMin, double realMax, double imagMin, double imagMax)
    {
        Complex[,] plane = new Complex[width, height];

        double realRange = realMax - realMin;
        double imagRange = imagMax - imagMin;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                double real = realMin + x * (realRange / (width - 1));
                double imag = imagMin + y * (imagRange / (height - 1));
                plane[x, y] = new Complex(real, imag);
            }
        }
        return plane;
    }
}