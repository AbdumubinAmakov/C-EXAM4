namespace ConsoleApp;

public class Circle:Shape
{
    public double Radius{get;set;}
    public Circle(){}
    public override double Area()
    {
        return Math.PI*Radius*Radius;
    }

}
