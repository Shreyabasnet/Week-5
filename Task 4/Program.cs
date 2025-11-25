class Program
{
    static void Main(string[] args)
    {
        Car myCar = new Car();
        myCar.Display();
        myCar.StartEngine();
        myCar.StopEngine();

        Console.WriteLine();

        Bike myBike = new Bike();
        myBike.Display();
        myBike.StartEngine();
        myBike.StopEngine();

        Console.ReadLine();
    }
}
