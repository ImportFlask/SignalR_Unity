using System;

public struct Color
{
    public float r, g, b, a;

    private static readonly Random _random = new Random();

    public Color(float r, float g, float b, float a = 1.0f)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        this.a = a;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Color c)
            return r == c.r && g == c.g && b == c.b && a == c.a;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(r, g, b, a);
    }

    public override string ToString()
    {
        return $"Color(r: {r}, g: {g}, b: {b}, a: {a})";
    }

    public static readonly Color White = new Color(1, 1, 1);

    public static Color GetRandom()
    {
        return new Color((float)_random.NextDouble(), (float)_random.NextDouble(), (float)_random.NextDouble());
    }
}