using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;
using System.Text.RegularExpressions;

namespace UserManagement.Domain.Validators;

public class NameValidator : IValidator<IUserValidationContext>
{
    public Task ValidateAsync(IUserValidationContext context)
    {
        ValidateField(context.FirstName, "First Name");
        ValidateField(context.LastName, "Last Name");
        return Task.CompletedTask;
    }

    private void ValidateField(string name, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new Exception($"{fieldName} is required.");
        if (name.Length < 2 || name.Length > 50) throw new Exception($"{fieldName} must be between 2 and 50 characters.");
        if (!Regex.IsMatch(name, @"^[a-zA-Z\s\-\']+$")) throw new Exception($"{fieldName} contains invalid characters.");
    }
}
