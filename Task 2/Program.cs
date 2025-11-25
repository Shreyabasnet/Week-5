class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 180;
        car.Seats = 5;

        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 120;
        bike.HasCarrier = true;

        Console.WriteLine("=== Car Info ===");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine("\n=== Motorcycle Info ===");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}
