namespace ATMSimulator.Models
{
   //balansi mxolod icvleba am klasidan.
   //ak aris yvela metodi
    public class Account
    {
        private decimal balance;

        public decimal Balance => balance;
        public LoanStatusType LoanStatus { get; private set; }
        public decimal LoanAmount { get; private set; }

        public Account(decimal initialBalance = 0m, LoanStatusType loanStatus = LoanStatusType.None, decimal loanAmount = 0m)
        {
            balance = initialBalance < 0 ? 0 : initialBalance;
            LoanStatus = loanStatus;
            LoanAmount = loanAmount < 0 ? 0 : loanAmount;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("tanxa unda iyos dadebiti");
            balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("tanxa unda iyos dadebiti");
            if (amount > balance) throw new InvalidOperationException("arasakmarisi tanxa.");
            balance -= amount;
        }

        public void RequestLoan(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("tanxa unda iyos dadebiti");
            if (LoanStatus == LoanStatusType.Pending) throw new InvalidOperationException("ukve gakvt sesxis motxovna");
            LoanStatus = LoanStatusType.Pending;
            LoanAmount = amount;
        }

        public void ApproveLoan()
        {
            if (LoanStatus != LoanStatusType.Pending) throw new InvalidOperationException("ar gakvt sesxze motxovna.");
            balance += LoanAmount;
            LoanStatus = LoanStatusType.Approved;
        }

        public void RejectLoan()
        {
            if (LoanStatus != LoanStatusType.Pending) throw new InvalidOperationException("sesxis motxovna ar arsebobs.");
            LoanStatus = LoanStatusType.Rejected;
            LoanAmount = 0m;
        }

        public override string ToString() => $"{balance:F2}|{LoanStatus}|{LoanAmount:F2}";
    }
}