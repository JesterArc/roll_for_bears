using System.ComponentModel.DataAnnotations;
using RollForBears.Modules.Shared_Kernel;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed class RegisterRequestDto : ValidatableDtoBase
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string Username { get; set; } = null!;
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = null!;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    public override (bool, string) IsValidDto()
    {
        //TODO: Set proper password requirements
        throw new NotImplementedException();
    }
}