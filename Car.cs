namespace ConsoleApp;

public class Car
{
    public string Brand{get;set;}=string.Empty;
    public string Model{get;set;}=string.Empty;
    public int Year{get;set;}
    public Car(){}
    public void Drive()
    {
        System.Console.WriteLine($"{Brand} {Model} is driving.");
    }
}
