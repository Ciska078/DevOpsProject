using System.Text.RegularExpressions;

/// <summary>
/// Represents an ATM system and PIN number authentication
/// </summary>

public class Program
{
    /// <summary>
    /// Inform the user that the system is ready for use
    /// Call the PinCheck() method to validate the PIN number
    /// </summary>
    public static void Main()
    {
        Console.WriteLine("Welcome to the ATM system!");

        PinCheck();
    }

    /// <summary>
    /// Prompt the user to enter their PIN number
    /// Check wether the entered number is correct and display messages
    /// </summary>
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

    /// <summary>
    /// Validate the PIN number format and complies the Regex rules
    /// </summary>
    /// <param name="enteredPin">The PIN entered by the user</param>
    /// <returns>True is the PIN is correct, else returns false</returns>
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
