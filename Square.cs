using System;

public class Square : Rectangle
{
    public Square()
    {
    }

    public Square(double side)
        : base(side, side)
    {
    }

    public Square(double side, string color, bool filled)
        : base(side, side, color, filled)
    {
    }

    public double GetSide()
    {
        return GetWidth();
    }

    public void SetSide(double side)
    {
        base.SetWidth(side);
        base.SetLength(side);
    }

    public override void SetWidth(double width)
    {
        base.SetWidth(width);
        base.SetLength(width);
    }

    public override void SetLength(double length)
    {
        base.SetWidth(length);
        base.SetLength(length);
    }

    public override string ToString()
    {
        return "A Square with side="
                + GetSide()
                + ", which is a subclass of "
                + base.ToString();
    }
}