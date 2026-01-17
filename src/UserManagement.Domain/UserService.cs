using UserManagement.Domain.Interfaces;
using UserManagement.Domain.Models;
using UserManagement.Contracts.DTOs;
using BC = BCrypt.Net.BCrypt;

namespace UserManagement.Domain;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEnumerable<IValidator<RegisterUserRequest>> _validators;

    public UserService(IUserRepository userRepository, IEnumerable<IValidator<RegisterUserRequest>> validators)
    {
        _userRepository = userRepository;
        _validators = validators;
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

        return MapToResponse(user);
    }

    public async Task<UserResponse?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        return MapToResponse(user);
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
