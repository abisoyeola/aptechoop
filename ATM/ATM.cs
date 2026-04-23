public class ATM
{

    private bool userAuthenticated = false;
    private string currentAccountNumber;
    private Account newAccount;
    public static Screen screen;

    public ATM()
    {
        newAccount = new Account();
        screen = new Screen();
    }



    public void displayWelcomeMessage()
    {
        Console.WriteLine("Welcome to the ATM!");
    }
    public void displayOptions()
    {
        Console.WriteLine("1. Create Account");
        Console.WriteLine("2. Insert Card");

    }
    public void displayMainMenu()
    {
        Console.WriteLine("Welcome to the ATM!");
        Console.WriteLine("1. Withdraw");
        Console.WriteLine("2. Deposit");
        Console.WriteLine("3. Check Balance");
        Console.WriteLine("4. Exit");
    }

    public void createAccount()
    {
        Console.WriteLine("Enter your first name:");
        string firstName = Console.ReadLine();

        Console.WriteLine("Enter your last name:");
        string lastName = Console.ReadLine();

        Console.WriteLine("Enter initial balance:");
        double initialBalance = Convert.ToDouble(Console.ReadLine());

        if (initialBalance < 1000)
        {
            Console.WriteLine("Initial balance must be at least N1000.");
            return;
        }

        newAccount.setFirstName(firstName);
        newAccount.setLastName(lastName);
        newAccount.setAvailableBalance(initialBalance);
        newAccount.generateAccountNumber();

        Console.Clear();

        Console.WriteLine("Account created successfully! Your account number is: " + newAccount.GetAccountNumber() + "\nFirst Name: " + newAccount.GetFirstName() + "\nLast Name: " + newAccount.GetLastName() + "\nAvailable Balance: $" + newAccount.GetAvailableBalance() + "\nLedger Balance: $" + newAccount.GetLedgerBalance());


    }

}