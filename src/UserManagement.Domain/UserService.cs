using UserManagement.Domain.Interfaces;
using UserManagement.Domain.Models;
using UserManagement.Contracts.DTOs;
using BC = BCrypt.Net.BCrypt;

namespace UserManagement.Domain;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEnumerable<IValidator<IUserValidationContext>> _validators;
    private readonly IEmailService _emailService;

    public UserService(
        IUserRepository userRepository,
        IEnumerable<IValidator<IUserValidationContext>> validators,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _validators = validators;
        _emailService = emailService;
    }

    public async Task<UserResponse> RegisterUserAsync(RegisterUserRequest request)
    {
        foreach (var validator in _validators)
        {
            await validator.ValidateAsync(request);
        }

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

        // Send welcome email
        await _emailService.SendEmailAsync(
            user.Email,
            "Welcome to User Management System",
            $"Hello {user.DisplayName},\n\nYour account has been successfully created. Welcome aboard!");

        return MapToResponse(user);
    }

    public async Task<UserResponse> UpdateUserAsync(string id, UpdateUserRequest request)
    {
        var existingUser = await _userRepository.GetByIdAsync(id);
        if (existingUser == null) throw new Exception("User not found.");

        request.Id = id;
        request.Email = existingUser.Email;

        foreach (var validator in _validators)
        {
            await validator.ValidateAsync(request);
        }

        existingUser.DisplayName = request.DisplayName;
        existingUser.PhoneNumber = NormalizePhoneNumber(request.PhoneNumber);
        existingUser.FirstName = request.FirstName.Trim();
        existingUser.LastName = request.LastName.Trim();
        existingUser.DateOfBirth = request.DateOfBirth;

        await _userRepository.UpdateAsync(existingUser);

        return MapToResponse(existingUser);
    }

    public async Task<UserResponse?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        return MapToResponse(user);
    }

    public async Task DeactivateUserAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) throw new Exception("User not found.");

        await _userRepository.DeleteAsync(id);
    }

    public async Task ActivateUserAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id, true);

        if (user == null) throw new Exception("User not found.");
        if (!user.IsDeleted) return; // Already active

        // Validation: Before reactivating, we must ensure there isn't another active account
        // with the same email or phone number.
        var existingEmail = await _userRepository.GetByEmailAsync(user.Email);
        if (existingEmail != null && existingEmail.Id != user.Id)
            throw new Exception("Cannot reactivate: email is already in use by another active account.");

        if (!string.IsNullOrEmpty(user.PhoneNumber))
        {
            var existingPhone = await _userRepository.GetByPhoneNumberAsync(user.PhoneNumber);
            if (existingPhone != null && existingPhone.Id != user.Id)
                throw new Exception("Cannot reactivate: phone number is already in use by another active account.");
        }

        user.IsDeleted = false;
        await _userRepository.UpdateAsync(user);
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(MapToResponse);
    }

    private string NormalizePhoneNumber(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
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
