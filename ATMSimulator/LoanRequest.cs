namespace ATMSimulator.Models
{
    public class LoanRequest
    {
        public ClientUser Client { get; }
        public decimal Amount => Client.Account.LoanAmount;
        public LoanStatusType Status => Client.Account.LoanStatus;

        public LoanRequest(ClientUser client) => Client = client;

        public override string ToString() =>
            $"client: {Client.Username} (ID: {Client.Id}) | Tanxa: {Amount:F2} | statusi: {Status}";
    }
}