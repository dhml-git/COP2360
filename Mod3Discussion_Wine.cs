using System;

public enum WineType
{
    White,
    Red,
    Sparkling
}

public class Wine
{
    public decimal Price;
    public int Year;
    public WineType Type;
    //This first constructor takes in only the price and type of wine
    public Wine(decimal price, WineType type)
    {
        Price = price;
        Type = type;
    }
    //This seccond constructor is if a year is specified along with the price and type
    public Wine(decimal price, int year, WineType type) : this(price, type)
    {
        Year = year;
    }
}


public class Program
{
    static void Main()
    {
        //This will use the first constructor as the year is not explicitly stated
        Wine wine1 = new Wine(19.99m, WineType.Sparkling);
        //This will use the overloaded constructor as now the year is explicitly stated
        Wine wine2 = new Wine(149.99m, 2019, WineType.White);
        //Outputs the values of wine1 and wine2 using console.writeline
        Console.WriteLine($"Wine Cost: ${wine1.Price}, Wine type: {wine1.Type}");
        Console.WriteLine($"Wine year: {wine2.Year}, Wine Cost: ${wine2.Price}, Wine type: {wine2.Type}");
    }
}