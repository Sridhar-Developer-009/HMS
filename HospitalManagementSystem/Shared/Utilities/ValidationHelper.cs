using System.Text.RegularExpressions;
using HospitalManagementSystem.Shared.Constants;
namespace HospitalManagementSystem.Shared.Utilities;
public static class ValidationHelper
{
    public static bool IsValidEmail(string email) => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    public static bool IsValidPhone(string phone) => Regex.IsMatch(phone, @"^[6-9]\d{9}$");
    public static bool IsValidUsername(string username) => Regex.IsMatch(username, @"^[A-Za-z0-9_]{4,50}$");
    public static bool IsStrongPassword(string password) => password.Length >= ApplicationConstants.PASSWORD_MIN_LENGTH && password.Any(char.IsUpper) && password.Any(ch => !char.IsLetterOrDigit(ch));
}
