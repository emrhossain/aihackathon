using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;
using System.Text.RegularExpressions;

namespace UserManagement.Domain.Validators;

public class EmailValidator : IValidator<RegisterUserRequest>
{
    private readonly IUserRepository _userRepository;

    public EmailValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ValidateAsync(RegisterUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || !Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new Exception("Invalid email format.");

        var existingEmail = await _userRepository.GetByEmailAsync(request.Email);
        if (existingEmail != null) throw new Exception("Email is already in use.");

        var deletedEmail = await _userRepository.GetDeletedByEmailAsync(request.Email);
        if (deletedEmail != null) throw new Exception("This account was previously deleted and must be restored by an admin.");
    }
}
