namespace UserManagement.Contracts.DTOs;

public interface IUserValidationContext
{
    string? Id { get; }
    string DisplayName { get; }
    string Email { get; }
    string PhoneNumber { get; }
    string FirstName { get; }
    string LastName { get; }
    DateTime? DateOfBirth { get; }
    string? Password { get; }
}

public class RegisterUserRequest : IUserValidationContext
{
    public string? Id => null;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string Password { get; set; } = string.Empty;
}

public class UpdateUserRequest : IUserValidationContext
{
    public string? Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty; // Not updatable but needed for validation rules (e.g. password check if re-used)
    public string PhoneNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Password => null; // Not updatable via this DTO
}

public class UserResponse
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; }
}
