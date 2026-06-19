using System.Text.RegularExpressions;

namespace UserManagementAPI.Helpers;

public static class UserValidator
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static string? ValidateUserFields(string? firstName, string? lastName, string? email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return "FirstName is required";

        if (firstName.Length > 100)
            return "FirstName must not exceed 100 characters";

        if (string.IsNullOrWhiteSpace(lastName))
            return "LastName is required";

        if (lastName.Length > 100)
            return "LastName must not exceed 100 characters";

        if (string.IsNullOrWhiteSpace(email))
            return "Email is required";

        if (email.Length > 255)
            return "Email must not exceed 255 characters";

        if (!EmailRegex.IsMatch(email))
            return "Email format is invalid";

        return null;
    }
}
