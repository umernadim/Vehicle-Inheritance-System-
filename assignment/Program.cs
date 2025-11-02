// See https://aka.ms/new-console-template for more information

List<Vehicle> vehicles = new();
vehicles.Add(new Car("Toyota", "Corolla", 2021, "Red", 4));
vehicles.Add(new Motorcycle("Harley-Davidson", "Street 750", 2020, "Black", "Standard"));

foreach (var vehicle in vehicles)
{
    vehicle.StartEngine();
    vehicle.Drive(50);
    Console.WriteLine();
}
abstract class Vehicle
{
    public string make { get; }
    public string model { get; }
    public int year { get; }
    public string color { get; protected set; }

    public Vehicle(string make, string model, int year, string color)
    {
        this.make = make;
        this.model = model;
        this.year = year;
        this.color = color;
    }

    public abstract void StartEngine();
    public virtual void Drive (int distance)
    {
        Console.WriteLine($"Driving {distance} miles.");
    }

}

class Car : Vehicle
{
    public int doors { get; set; }
    public Car(string make, string model, int year, string color, int doors)
        : base(make, model, year, color)
    {
        this.doors = doors;
    }
    public override void StartEngine()
    {
        Console.WriteLine("The car's engline starts with a low humm");
    }
    public override void Drive(int distance)
    {
        Console.WriteLine($"The car drives smoothly for {distance} miles.");
    }
}

class Motorcycle : Vehicle
{
    public string hadlebars { get; set; }
    public Motorcycle(string make, string model, int year, string color, string hadlebars)
        : base(make, model, year, color)
    {
        this.hadlebars = hadlebars;
    }
    public override void StartEngine()
    {
        Console.WriteLine("The motorcycle roars to life.");
    }
}