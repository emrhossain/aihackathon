using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;

namespace UserManagement.Domain.Validators;

public class AgeValidator : IValidator<IUserValidationContext>
{
    public Task ValidateAsync(IUserValidationContext context)
    {
        if (context.DateOfBirth.HasValue)
        {
            var age = DateTime.Today.Year - context.DateOfBirth.Value.Year;
            if (context.DateOfBirth.Value > DateTime.Today.AddYears(-age)) age--;
            if (age < 13) throw new Exception("User must be at least 13 years old.");
        }
        return Task.CompletedTask;
    }
}
