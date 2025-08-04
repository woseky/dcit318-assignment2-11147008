/* 
 * - Define an abstract class called Shape with an abstract method GetArea().
- Create a derived class Circle that implements GetArea() to calculate the area of a 
circle.
- Create another derived class Rectangle that implements GetArea() to calculate the 
area of a rectangle.
- In the Main method, create instances of Circle and Rectangle, and display their 
areas
*/

using System;

abstract class Shape
{
    public abstract double GetArea();
}

class Circle : Shape
{
    private double radius;
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public override double GetArea()
    {
        return Math.Round(Math.PI * radius * radius,3);
    }
}


class Rectangle : Shape
{
    private double width;
    private double height;
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    public override double GetArea()
    {
        return width * height;
    }
}


class Program
{
    static void Main(string[] args)
    {
        Shape circle = new Circle(5);
        Console.WriteLine($"Area of Circle: {circle.GetArea()}");
        Shape rectangle = new Rectangle(4, 6);
        Console.WriteLine($"Area of Rectangle: {rectangle.GetArea()}");
    }
}