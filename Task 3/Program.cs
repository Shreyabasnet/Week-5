class Program
{
    static void Main(string[] args)
    {
        
        Printer printer = new Printer();

        printer.Print("Hello World!");   
        printer.Print(123);              
        printer.Print("Repeated message", 3); 

        Console.WriteLine("\n----------------------------\n");

      
        NepaliTeacher npTeacher = new NepaliTeacher();
        npTeacher.Name = "Anuska";
        Console.WriteLine("Nepali Teacher: " + npTeacher.Name);
        npTeacher.Teaching();
        npTeacher.SalaryInfo();

        Console.WriteLine();

        EnglishTeacher engTeacher = new EnglishTeacher();
        engTeacher.Name = "Shailja";
        Console.WriteLine("English Teacher: " + engTeacher.Name);
        engTeacher.Teaching();
        engTeacher.SalaryInfo();

        Console.ReadLine();
    }
}
