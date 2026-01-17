using UserManagement.Domain.Interfaces;
using UserManagement.Domain.Models;
using UserManagement.Contracts.DTOs;
using System.Text.RegularExpressions;
using BC = BCrypt.Net.BCrypt;

namespace UserManagement.Domain;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> RegisterUserAsync(RegisterUserRequest request)
    {
        await ValidateRegistrationAsync(request);

        var user = new User
        {
            DisplayName = request.DisplayName,
            Email = request.Email.ToLower().Trim(),
            PhoneNumber = NormalizePhoneNumber(request.PhoneNumber),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DateOfBirth = request.DateOfBirth,
            PasswordHash = BC.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _userRepository.AddAsync(user);

        return MapToResponse(user);
    }

    public async Task<UserResponse?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        return MapToResponse(user);
    }

    private async Task ValidateRegistrationAsync(RegisterUserRequest request)
    {
        // 1. Name Validation
        ValidateName(request.FirstName, "First Name");
        ValidateName(request.LastName, "Last Name");

        // 2. Email Validation & Uniqueness
        if (string.IsNullOrWhiteSpace(request.Email) || !Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new Exception("Invalid email format.");

        var existingEmail = await _userRepository.GetByEmailAsync(request.Email);
        if (existingEmail != null) throw new Exception("Email is already in use.");

        var deletedEmail = await _userRepository.GetDeletedByEmailAsync(request.Email);
        if (deletedEmail != null) throw new Exception("This account was previously deleted and must be restored by an admin.");

        // 3. Phone Validation & Uniqueness
        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            var normalizedPhone = NormalizePhoneNumber(request.PhoneNumber);
            if (!Regex.IsMatch(normalizedPhone, @"^\+8801[3-9]\d{8}$")) // BD format example
                throw new Exception("Invalid mobile number format. Expected +8801XXXXXXXXX");

            var existingPhone = await _userRepository.GetByPhoneNumberAsync(normalizedPhone);
            if (existingPhone != null) throw new Exception("Mobile number is already in use.");

            var deletedPhone = await _userRepository.GetDeletedByPhoneNumberAsync(normalizedPhone);
            if (deletedPhone != null) throw new Exception("This mobile number was previously associated with a deleted account.");
        }

        // 4. Age Validation
        if (request.DateOfBirth.HasValue)
        {
            var age = DateTime.Today.Year - request.DateOfBirth.Value.Year;
            if (request.DateOfBirth.Value > DateTime.Today.AddYears(-age)) age--;
            if (age < 13) throw new Exception("User must be at least 13 years old.");
        }

        // 5. Password Policy
        ValidatePassword(request.Password, request.Email, request.PhoneNumber);
    }

    private void ValidateName(string name, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new Exception($"{fieldName} is required.");
        if (name.Length < 2 || name.Length > 50) throw new Exception($"{fieldName} must be between 2 and 50 characters.");
        if (!Regex.IsMatch(name, @"^[a-zA-Z\s\-\']+$")) throw new Exception($"{fieldName} contains invalid characters.");
    }

    private void ValidatePassword(string password, string email, string phone)
    {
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

        // Simple weak password check
        var weakPasswords = new[] { "Password123!", "Welcome123!", "Admin123!" };
        if (weakPasswords.Contains(password, StringComparer.OrdinalIgnoreCase))
            throw new Exception("Password is too common. Please choose a more complex one.");
    }

    private string NormalizePhoneNumber(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
        // Basic normalization: remove spaces, - etc
        return phone.Replace(" ", "").Replace("-", "");
    }

    private UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            DateOfBirth = user.DateOfBirth,
            CreatedAt = user.CreatedAt
        };
    }
}
