using ATMSimulator.Services;

namespace ATMSimulator.Models
{
    public class ClientUser : User
    {
        public Account Account { get; }

        public ClientUser(int id, string username, string password, Account account)
            : base(id, username, password)
        {
            Account = account;
        }

        public override UserRole Role => UserRole.Client;

        public override bool DisplayMenu(ATMSystem system)
        {
            Console.WriteLine($"Client Menu ({Username})");
            Console.WriteLine("1.balansis shemowmeba\n 2.tanxis shetena\n 3.tanxis gatana\n 4.sesxis motxovna\n 5.sesxis statusi\n 6.exit");
            Console.Write("airchiet metodi: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine($"balance: {Account.Balance:F2}");
                    break;
                case "2":
                    RunMoneyAction(Account.Deposit, amount => $"shetanilia {amount:F2}. balance: {Account.Balance:F2}");
                    break;
                case "3":
                    RunMoneyAction(Account.Withdraw, amount => $"gatanilia {amount:F2}. balance: {Account.Balance:F2}");
                    break;
                case "4":
                    RunMoneyAction(Account.RequestLoan, amount => "motxovna gagzavnilia.");
                    break;
                case "5":
                    Console.WriteLine($"Sesxis statusi: {Account.LoanStatus} | moculoba: {Account.LoanAmount:F2}");
                    break;
                case "6":
                    return false;
                default:
                    Console.WriteLine("araswori metodi");
                    break;
            }
            return true;
        }

        private void RunMoneyAction(Action<decimal> action, Func<decimal, string> successMessage)
        {
            Console.Write("sheiyvanet metodi: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("araswori metodi");
                return;
            }

            try
            {
                action(amount);
                Console.WriteLine(successMessage(amount));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"shecdoma: {ex.Message}");
            }
        }
    }
}