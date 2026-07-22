using System.Text.RegularExpressions;

namespace StudentPerformanceManagementSystem.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}