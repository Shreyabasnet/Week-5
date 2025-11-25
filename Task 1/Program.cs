class Program
{
    static void Main(string[] args)
    {
        BankAccount myAccount = new BankAccount("ACC123456", 5000);

        Console.WriteLine("Account Number: " + myAccount.AccountNumber);

        myAccount.Deposit(2000);

        myAccount.Withdraw(1500);

        Console.WriteLine("Remaining Balance: " + myAccount.Balance);

        Console.ReadLine();
    }
}
