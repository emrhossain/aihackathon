using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;
using System.Text.RegularExpressions;

namespace UserManagement.Domain.Validators;

public class PasswordValidator : IValidator<IUserValidationContext>
{
    public Task ValidateAsync(IUserValidationContext context)
    {
        // Only validate password if it's provided (registration flow)
        if (string.IsNullOrEmpty(context.Password)) return Task.CompletedTask;

        var password = context.Password;
        var email = context.Email;
        var phone = context.PhoneNumber;

        if (password.Length < 10) throw new Exception("Password must be at least 10 characters long.");
        if (!Regex.IsMatch(password, @"[A-Z]")) throw new Exception("Password must contain at least one uppercase letter.");
        if (!Regex.IsMatch(password, @"[a-z]")) throw new Exception("Password must contain at least one lowercase letter.");
        if (!Regex.IsMatch(password, @"[0-9]")) throw new Exception("Password must contain at least one digit.");
        if (!Regex.IsMatch(password, @"[\W_]")) throw new Exception("Password must contain at least one special character.");

        var emailPrefix = email.Split('@')[0];
        if (password.Contains(emailPrefix, StringComparison.OrdinalIgnoreCase))
            throw new Exception("Password cannot contain the email prefix.");

        if (!string.IsNullOrEmpty(phone))
        {
            var phoneSuffix = phone.Length > 6 ? phone.Substring(phone.Length - 6) : phone;
            if (password.Contains(phoneSuffix))
                throw new Exception("Password cannot contain a mobile number substring.");
        }

        var weakPasswords = new[] { "Password123!", "Welcome123!", "Admin123!" };
        if (weakPasswords.Contains(password, StringComparer.OrdinalIgnoreCase))
            throw new Exception("Password is too common. Please choose a more complex one.");

        return Task.CompletedTask;
    }
}
