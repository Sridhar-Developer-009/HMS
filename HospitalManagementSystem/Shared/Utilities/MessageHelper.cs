namespace HospitalManagementSystem.Shared.Utilities;
public static class MessageHelper
{
    public static void Success(string message) => Console.WriteLine($"✅ {message}");
    public static void Error(string message) => Console.WriteLine($"❌ {message}");
    public static void Warning(string message) => Console.WriteLine($"⚠ {message}");
}
