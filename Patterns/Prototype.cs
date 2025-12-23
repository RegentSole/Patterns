// Prototype/IShape.cs
using System;

public interface IShape : ICloneable
{
    string Name { get; }
    void SetPosition(float x, float y, float z);
    void SetColor(string color);
    string GetInfo();
}

// Prototype/Cube.cs
public class Cube : IShape
{
    public string Name => "Cube";
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Z { get; private set; }
    public float Size { get; private set; }
    public string Color { get; private set; }

    public Cube(float x, float y, float z, float size, string color)
    {
        X = x;
        Y = y;
        Z = z;
        Size = size;
        Color = color;
    }

    public void SetPosition(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public void SetColor(string color)
    {
        Color = color;
    }

    public string GetInfo() =>
        $"Cube at ({X}, {Y}, {Z}), Size: {Size}, Color: {Color}";

    public object Clone()
    {
        return new Cube(X, Y, Z, Size, Color);
    }
}

// Prototype/Sphere.cs
public class Sphere : IShape
{
    public string Name => "Sphere";
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Z { get; private set; }
    public float Radius { get; private set; }
    public string Color { get; private set; }

    public Sphere(float x, float y, float z, float radius, string color)
    {
        X = x;
        Y = y;
        Z = z;
        Radius = radius;
        Color = color;
    }

    public void SetPosition(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public void SetColor(string color)
    {
        Color = color;
    }

    public string GetInfo() =>
        $"Sphere at ({X}, {Y}, {Z}), Radius: {Radius}, Color: {Color}";

    public object Clone()
    {
        return new Sphere(X, Y, Z, Radius, Color);
    }
}