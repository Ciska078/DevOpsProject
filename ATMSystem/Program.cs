using System.Net.NetworkInformation;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to the ATM system!");

        PinCheck();
    }
    static void PinCheck()
    {
        int pin = 1234;

        Console.WriteLine("Enter your PIN number: ");
        int.TryParse(Console.ReadLine(), out int enteredPin);

        if (enteredPin == pin)
        {
            Console.WriteLine("Your PIN number is correct");
        }
        else
        {
            Console.WriteLine("Error: Incorrect PIN entered");
        }
    }

}
