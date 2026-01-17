using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;

namespace UserManagement.Domain.Validators;

public class AgeValidator : IValidator<RegisterUserRequest>
{
    public Task ValidateAsync(RegisterUserRequest request)
    {
        if (request.DateOfBirth.HasValue)
        {
            var age = DateTime.Today.Year - request.DateOfBirth.Value.Year;
            if (request.DateOfBirth.Value > DateTime.Today.AddYears(-age)) age--;
            if (age < 13) throw new Exception("User must be at least 13 years old.");
        }
        return Task.CompletedTask;
    }
}
