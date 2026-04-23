public class EntryPoint
{
    public static void Main(string[] args)
    {
        ATM atm = new ATM();
        // Screen screen = new Screen();

        atm.displayWelcomeMessage();
        atm.displayOptions();

        ATM.screen.displayMessage("Please select an option:");
        string userInput = Console.ReadLine();

        while (userInput == "1" || userInput == "2")
        {
            if (userInput == "1")
            {
                Console.Clear();
                atm.createAccount();
                atm.displayOptions();
            }
            else if (userInput == "2")
            {
                Console.Clear();
                atm.displayMainMenu();
                Console.Write("Enter your choice: ");
            }
            ATM.screen.displayMessage("Please select an option:");
            userInput = Console.ReadLine();
        }



        //atm.displayMainMenu();

        // screen.displayMessage("Please select an option:");
    }
}