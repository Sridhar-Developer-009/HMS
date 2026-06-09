namespace HospitalManagementSystem.Shared.Utilities;
public static class ConfirmationHelper
{
    public static bool Confirm(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (Y/N): ");
            var key = Console.ReadLine()?.Trim().ToUpperInvariant();
            if (key == "Y") return true;
            if (key == "N") return false;
            Console.WriteLine("Please enter Y or N.");
        }
    }
}
