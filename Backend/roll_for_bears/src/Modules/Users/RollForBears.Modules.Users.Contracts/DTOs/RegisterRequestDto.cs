using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using RollForBears.Modules.Shared_Kernel;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed partial class RegisterRequestDto : ValidatableDtoBase
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string Username { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    public override (bool, string) IsValidDto()
    {
        // according to SP 800-63B-4, 2025 passwords should favor passphrases instead of complex requirements
        // in accordance, password will have length requirement of at least 15 with
        // upper limit set to double the recommended minimum (128)
        // additionally 1 uppercase, 1 number and 1 special char, just in case
        // excluded slashes for safety reasons
        return PasswordRegex().IsMatch(Password) ? (true, "") : (false, "Invalid password");
    }

    [GeneratedRegex(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$_%^&*()-])[^/\\]{15,128}$")]
    private static partial Regex PasswordRegex();
}