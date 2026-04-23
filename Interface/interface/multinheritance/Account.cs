public abstract class EmpAccount
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; set; }

    public abstract void Deposit(decimal amount);
    public abstract void Withdraw(decimal amount);
}