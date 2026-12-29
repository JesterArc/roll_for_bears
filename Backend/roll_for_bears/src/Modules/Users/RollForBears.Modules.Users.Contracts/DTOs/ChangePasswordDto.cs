using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using RollForBears.Modules.Shared_Kernel;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed partial class ChangePasswordDto : ValidatableDtoBase
{
    [Required]
    public string OldPassword { get; set; }
    [Required]
    public string RepeatedOldPassword { get; set; }
    [Required]
    public string NewPassword { get; set; }
    
    public override (bool, string) IsValidDto()
    {
        // according to SP 800-63B-4, 2025 passwords should favor passphrases instead of complex requirements
        // in accordance, password will have length requirement of at least 15 with
        // upper limit set to double the recommended minimum (128)
        // additionally 1 uppercase, 1 number and 1 special char, just in case
        // excluded slashes for safety reasons
        if (OldPassword != RepeatedOldPassword)
        {
            return (false, "Passwords do not match");
        }
        return PasswordRegex().IsMatch(NewPassword) ? (true, "") : (false, "Invalid password");
    }

    [GeneratedRegex(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$_%^&*()-])[^/\\]{15,128}$")]
    private static partial Regex PasswordRegex();
}