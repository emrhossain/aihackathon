using UserManagement.Domain.Interfaces;
using UserManagement.Contracts.DTOs;
using System.Text.RegularExpressions;

namespace UserManagement.Domain.Validators;

public class PhoneValidator : IValidator<IUserValidationContext>
{
    private readonly IUserRepository _userRepository;

    public PhoneValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ValidateAsync(IUserValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(context.PhoneNumber)) return;

        var normalizedPhone = context.PhoneNumber.Replace(" ", "").Replace("-", "");
        if (!Regex.IsMatch(normalizedPhone, @"^\+8801[3-9]\d{8}$"))
            throw new Exception("Invalid mobile number format. Expected +8801XXXXXXXXX");

        var existingPhone = await _userRepository.GetByPhoneNumberAsync(normalizedPhone);
        if (existingPhone != null && existingPhone.Id != context.Id)
            throw new Exception("Mobile number is already in use.");

        var deletedPhone = await _userRepository.GetDeletedByPhoneNumberAsync(normalizedPhone);
        if (deletedPhone != null && deletedPhone.Id != context.Id)
            throw new Exception("This mobile number was previously associated with a deleted account.");
    }
}
