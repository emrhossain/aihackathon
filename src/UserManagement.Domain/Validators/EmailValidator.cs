using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;
using System.Text.RegularExpressions;

namespace UserManagement.Domain.Validators;

public class EmailValidator : IValidator<IUserValidationContext>
{
    private readonly IUserRepository _userRepository;

    public EmailValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ValidateAsync(IUserValidationContext context)
    {
        // For updates, email might not be provided or change, but rules say email cannot be updated.
        // However, if we use this for registration, we check uniqueness.
        // If Id is null, it's registration.
        if (string.IsNullOrEmpty(context.Id))
        {
            if (string.IsNullOrWhiteSpace(context.Email) || !Regex.IsMatch(context.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("Invalid email format.");

            var existingEmail = await _userRepository.GetByEmailAsync(context.Email);
            if (existingEmail != null) throw new Exception("Email is already in use.");

            var deletedEmail = await _userRepository.GetDeletedByEmailAsync(context.Email);
            if (deletedEmail != null) throw new Exception("This account was previously deleted and must be restored by an admin.");
        }
    }
}
