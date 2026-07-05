using ATMSimulator.Services;
using System.Text;


try
{
    new ATMSystem("Users.txt").Run();
}
catch (Exception ex)
{
    Console.WriteLine($"shecdoma: {ex.Message}");
}