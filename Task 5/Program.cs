class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop myLaptop = new Laptop("Asus", 1200);
        Smartphone myPhone = new Smartphone("Iphone", 800);

        store.AddDevice(myLaptop);
        store.AddDevice(myPhone);

        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
