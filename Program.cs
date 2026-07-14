using System;

class Program
{
    static void Main(string[] args)
    {
        Shape shape = new Shape();
        Console.WriteLine(shape);

        shape = new Shape("red", false);
        Console.WriteLine(shape);




        Circle circle = new Circle();
        Console.WriteLine(circle);

        circle = new Circle(3.5);
        Console.WriteLine(circle);

        circle = new Circle(3.5, "indigo", false);
        Console.WriteLine(circle);

        Console.WriteLine("Area = " + circle.GetArea());
        Console.WriteLine("Perimeter = " + circle.GetPerimeter());




        Rectangle rectangle = new Rectangle();
        Console.WriteLine(rectangle);

        rectangle = new Rectangle(2.3, 5.8);
        Console.WriteLine(rectangle);

        rectangle = new Rectangle(2.5, 3.8, "orange", true);
        Console.WriteLine(rectangle);

        Console.WriteLine("Area = " + rectangle.GetArea());
        Console.WriteLine("Perimeter = " + rectangle.GetPerimeter());



        Square square = new Square();
        Console.WriteLine(square);

        square = new Square(2.3);
        Console.WriteLine(square);

        square = new Square(5.8, "yellow", true);
        Console.WriteLine(square);

        Console.WriteLine("Area = " + square.GetArea());
        Console.WriteLine("Perimeter = " + square.GetPerimeter());

        square.SetSide(4);
        Console.WriteLine(square);

        square.SetWidth(6);
        Console.WriteLine(square);

        square.SetLength(8);
        Console.WriteLine(square);

    }
}