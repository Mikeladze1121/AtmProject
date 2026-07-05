using ATMSimulator.Models;

namespace ATMSimulator.Services
{
    //register, autorizacia, menu.
    public class ATMSystem
    {
        private readonly List<User> users;
        private readonly FileManager fileManager;

        public ATMSystem(string dataFilePath = "Users.txt")
        {
            fileManager = new FileManager(dataFilePath);
            users = fileManager.LoadUsers();

            if (!users.Any(u => u.Role == UserRole.Admin))
            {
                users.Add(new AdminUser(GenerateNextId(), "admin", "admin123"));
                SaveData();
            }
        }

        public void Run()
        {
            Console.WriteLine("ATM System");
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n1.avtorizacia\n 2.registracia\n 3.exit");
                Console.Write("airchiet metodi: ");

                switch (Console.ReadLine())
                {
                    case "1": LoginFlow(); break;
                    case "2": RegisterFlow(); break;
                    case "3": exit = true; Console.WriteLine("Bye!"); break;
                    default: Console.WriteLine("araswori archevani"); break;
                }
            }
        }

        private void RegisterFlow()
        {
            Console.Write("User Name: ");
            string username = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("sheiyvanet saxeli!");
                return;
            }
            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("saxeli ukve arsebobs");
                return;
            }

            Console.Write("paroli (min. 4 symbolo): ");
            string password = Console.ReadLine() ?? string.Empty;
            if (password.Length < 4)
            {
                Console.WriteLine("paroli sustia.");
                return;
            }

            Console.Write("sawyisi balansi: ");
            decimal.TryParse(Console.ReadLine(), out decimal balance);
            if (balance < 0) balance = 0;

            var client = new ClientUser(GenerateNextId(), username, password, new Account(balance));
            users.Add(client);
            SaveData();
            Console.WriteLine($"warmatebit daregistrirda. ID: {client.Id}");
        }

        private void LoginFlow()
        {
            Console.Write("User Name: ");
            string username = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Paroli: ");
            string password = Console.ReadLine() ?? string.Empty;

            User? user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null || !user.ValidatePassword(password))
            {
                Console.WriteLine("momxmarebeli ar arsebobs an arasworia paroli");
                return;
            }

            Console.WriteLine($"warmatebit shexvedit, {user.Username}!");
            while (user.DisplayMenu(this)) SaveData();
            SaveData();
        }

        public void SaveData() => fileManager.SaveUsers(users);

        public void ListAllUsers()
        {
            foreach (var u in users)
            {
                if (u is ClientUser c)
                    Console.WriteLine($"ID: {c.Id} | {c.Username} | Client | Balance: {c.Account.Balance:F2} | Sesxi: {c.Account.LoanStatus}");
                else
                    Console.WriteLine($"ID: {u.Id} | {u.Username} | Admin");
            }
        }

        public List<LoanRequest> GetPendingLoanRequests() =>
            users.OfType<ClientUser>()
                 .Where(c => c.Account.LoanStatus == LoanStatusType.Pending)
                 .Select(c => new LoanRequest(c))
                 .ToList();

        public void ProcessLoanDecision(int clientId, bool approve)
        {
            var client = users.OfType<ClientUser>().FirstOrDefault(c => c.Id == clientId)
                ?? throw new InvalidOperationException("client ver moidzebna");

            if (approve) client.Account.ApproveLoan();
            else client.Account.RejectLoan();
            SaveData();
        }

        private int GenerateNextId() => users.Count == 0 ? 1001 : users.Max(u => u.Id) + 1;
    }
}