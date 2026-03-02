namespace Code_Challenge___Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckingAcct checking = new CheckingAcct("John", "Doe", 2500.0m);
            SavingsAcct saving = new SavingsAcct("John", "Doe", 1000.0m, 0.03m);

            saving.Withdraw(100);           //checking the condition (3 free withdrawals, additional charge hereafter)
            saving.Withdraw(100);
            saving.Withdraw(50);
            saving.Withdraw(50);
            Console.WriteLine(saving.Balance);

            Console.WriteLine( checking.Balance);       //checking overdraw fee.
            checking.Withdraw(5000.0m);
            Console.WriteLine(checking.Balance);
            
        }
    }
}
