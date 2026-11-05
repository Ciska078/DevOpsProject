using System.Text.RegularExpressions;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Welcome to the ATM system!");

        PinCheck();
    }
    public static void PinCheck()
    {

        Console.WriteLine("Enter your PIN number: ");
        int.TryParse(Console.ReadLine(), out int enteredPin);

        if (IsCorrectPin(enteredPin))
        {
            Console.WriteLine("Your PIN number is correct");
        }
        else
        {
            Console.WriteLine("Error: Incorrect PIN entered");
        }
    }
    public static bool IsCorrectPin(int enteredPin)
    {
        string pattern = @"^\d{4}$";
        int pin = 1234;

        if(Regex.IsMatch(enteredPin.ToString(), pattern))
        {
            return enteredPin == pin;
        }

        return false;
    }

}
