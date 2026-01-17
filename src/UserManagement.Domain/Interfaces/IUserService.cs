using UserManagement.Domain.Models;
using UserManagement.Contracts.DTOs;

namespace UserManagement.Domain.Interfaces;

public interface IUserService
{
    Task<UserResponse> RegisterUserAsync(RegisterUserRequest request);
    Task<UserResponse?> GetByIdAsync(string id);
    Task<UserResponse> UpdateUserAsync(string id, UpdateUserRequest request);
    Task DeactivateUserAsync(string id);
    Task ActivateUserAsync(string id);
    Task<IEnumerable<UserResponse>> GetAllAsync();
}
