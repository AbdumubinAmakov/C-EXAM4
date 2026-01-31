namespace ConsoleApp;

public class Rectangle:Shape
{
    public double With{get;set;}
    public double Height{get;set;}
    public Rectangle(){}
    public override double Area()
    {
        return With*Height;
    }
}
