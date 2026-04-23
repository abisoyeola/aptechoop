public class Account
{
    private string accountNumber;
    private string FirstName;
    private string LastName;
    private double availableBalance;
    private double ledgerBalance;


    public Account()
    {

    }

    // public Account(string accountNumber, string firstName, string lastName, double initialBalance, double ledgerBalance)
    // {
    //     this.accountNumber = accountNumber;
    //     this.FirstName = firstName;
    //     this.LastName = lastName;
    //     this.availableBalance = initialBalance;
    //     this.ledgerBalance = ledgerBalance;
    // }

    public void generateAccountNumber()
    {
        Random random = new Random();
        for (int i = 0; i < 10; i++)
        {
            accountNumber += random.Next(0, 10).ToString();
        }
        accountNumber = accountNumber;
    }

    public void setFirstName(string firstName)
    {
        this.FirstName = firstName;
    }

    public void setLastName(string lastName)
    {
        this.LastName = lastName;
    }
    public void setAvailableBalance(double availableBalance)
    {
        this.ledgerBalance = availableBalance;
        this.availableBalance = availableBalance - 1000;
    }
    public void setLedgerBalance(double ledgerBalance)
    {
        this.ledgerBalance = ledgerBalance;
    }

    public string GetFirstName()
    {
        return FirstName;
    }
    public string GetLastName()
    {
        return LastName;
    }
    public double GetInitialBalance()
    {
        return availableBalance;
    }
    public double GetLedgerBalance()
    {
        return ledgerBalance;
    }


    public string GetAccountNumber()
    {
        return accountNumber;
    }

    public double GetAvailableBalance()
    {
        return availableBalance;
    }

    public void Deposit(double amount)
    {
        availableBalance += amount;
    }

    public void Withdraw(double amount)
    {
        if (amount <= availableBalance)
        {
            availableBalance -= amount;
        }
        else
        {
            Console.WriteLine("Insufficient funds.");
        }
    }
}