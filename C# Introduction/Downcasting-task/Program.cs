using System;
class Program
{
    static void Main()
    {
        Celsius c = new Celsius(12);
        Kelvin k = c; 
        Console.WriteLine($"{c} = {k}");
    }
}

class Kelvin
{
    public double Degree { get; set; }
    public Kelvin(double degree)
    {
        Degree = degree;
    }

    public override string ToString()
    {
        return $"{Degree}K";
    }
}

class Celsius
{
    public double Degree { get; set; }

    public Celsius(double degree)
    {
        Degree = degree;
    }
    public static implicit operator Kelvin(Celsius c)
    {
        return new Kelvin(c.Degree + 273);
    }
    public override string ToString()
    {
        return $"{Degree}°C";
    }
}
