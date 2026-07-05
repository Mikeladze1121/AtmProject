using ATMSimulator.Services;

namespace ATMSimulator.Models
{
    public class AdminUser : User
    {
        public AdminUser(int id, string username, string password) : base(id, username, password) { }

        public override UserRole Role => UserRole.Admin;

        public override bool DisplayMenu(ATMSystem system)
        {
            Console.WriteLine($"admin menu ({Username})");
            Console.WriteLine("1.momxmareblebis naxva\n 2.dasadasturebeli sesxebi\n 3.sesxis damtkiceba/uaryofa\n 4.exit");
            Console.Write("airchiet svla: ");

            switch (Console.ReadLine())
            {
                case "1":
                    system.ListAllUsers();
                    break;
                case "2":
                    ShowPendingLoans(system);
                    break;
                case "3":
                    HandleLoanDecision(system);
                    break;
                case "4":
                    return false;
                default:
                    Console.WriteLine("araswori svla");
                    break;
            }
            return true;
        }

        private void ShowPendingLoans(ATMSystem system)
        {
            var pending = system.GetPendingLoanRequests();
            if (pending.Count == 0)
            {
                Console.WriteLine("molodinshi myofi sesxi ar arsebobs.");
                return;
            }
            foreach (var r in pending) Console.WriteLine(r);
        }

        private void HandleLoanDecision(ATMSystem system)
        {
            var pending = system.GetPendingLoanRequests();
            if (pending.Count == 0)
            {
                Console.WriteLine("molodinshi myofi sesxi ar arsebobs.");
                return;
            }
            ShowPendingLoans(system);

            Console.Write("Client ID");
            if (!int.TryParse(Console.ReadLine(), out int clientId))
            {
                Console.WriteLine("Incorrect ID.");
                return;
            }

            Console.Write("Approve (A) or Reject (R)");
            string? decision = Console.ReadLine()?.Trim().ToUpper();

            try
            {
                if (decision == "A") { system.ProcessLoanDecision(clientId, true); Console.WriteLine("sesxi damtkicda."); }
                else if (decision == "R") { system.ProcessLoanDecision(clientId, false); Console.WriteLine("sesxi uaryofilia"); }
                else Console.WriteLine("araswori archevani");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"shecdoma: {ex.Message}");
            }
        }
    }
}