using System;
using TestParsera;

public class DynamicMethod
{
    public static ComplexNumber Execute()
    {
        ComplexNumber output = new(0);
        double l0 = 2;
        output = new(l0);
        return output;
    }
}