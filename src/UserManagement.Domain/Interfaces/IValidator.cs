using UserManagement.Contracts.DTOs;

namespace UserManagement.Domain.Interfaces;

public interface IValidator<T> where T : IUserValidationContext
{
    Task ValidateAsync(T context);
}
