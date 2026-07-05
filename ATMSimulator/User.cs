using ATMSimulator.Services;

namespace ATMSimulator.Models
{
    public abstract class User
    {
        protected string password;

        public int Id { get; }
        public string Username { get; }

        protected User(int id, string username, string password)
        {
            Id = id;
            Username = username;
            this.password = password;
        }

        public bool ValidatePassword(string inputPassword) => password == inputPassword;

        internal string GetPasswordForStorage() => password;

        public abstract UserRole Role { get; }

        //true-gagrdzeleba/false-dasruleba
        public abstract bool DisplayMenu(ATMSystem system);
    }
}