using ATMSimulator.Models;

namespace ATMSimulator.Services
{
   
    //ID|Username|Password|Role|Balance|LoanStatus|LoanAmount
    public class FileManager
    {
        private readonly string filePath;

        public FileManager(string filePath = "Users.txt") => this.filePath = filePath;

        public List<User> LoadUsers()
        {
            var users = new List<User>();
            if (!File.Exists(filePath)) return users;

            try
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("//")) continue;
                    try { users.Add(ParseLine(line)); }
                    catch (Exception ex) { Console.WriteLine($"gafrtxileba: '{line}' - {ex.Message}"); }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"shecdoma: {ex.Message}");
            }
            return users;
        }

        public void SaveUsers(List<User> users)
        {
            try
            {
                var lines = new List<string> {"ID|Username|Password|Role|Balance|LoanStatus|LoanAmount"};
                lines.AddRange(users.Select(FormatUser));
                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"shecdoma chawerisas: {ex.Message}");
            }
        }

        private string FormatUser(User user) => user switch
        {
            ClientUser c => $"{c.Id}|{c.Username}|{c.GetPasswordForStorage()}|{UserRole.Client}|{c.Account}",
            AdminUser a => $"{a.Id}|{a.Username}|{a.GetPasswordForStorage()}|{UserRole.Admin}||{LoanStatusType.None}|",
            _ => throw new InvalidOperationException("ucnobi tipi.")
        };

        private User ParseLine(string line)
        {
            string[] p = line.Split('|');
            if (p.Length < 7) throw new FormatException("araswori strikoni.");

            int id = int.Parse(p[0].Trim());
            string username = p[1].Trim();
            string password = p[2].Trim();
            decimal balance = decimal.Parse(p[4].Trim());
            decimal loanAmount = decimal.Parse(p[6].Trim());

            if (!Enum.TryParse<UserRole>(p[3].Trim(), true, out var role))
                throw new FormatException($"ucnobi roli: {p[3]}");

            if (role == UserRole.Admin) return new AdminUser(id, username, password);

            Enum.TryParse<LoanStatusType>(p[5].Trim(), true, out var loanStatus);
            return new ClientUser(id, username, password, new Account(balance, loanStatus, loanAmount));
        }
    }
}