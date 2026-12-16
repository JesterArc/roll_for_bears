using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using RollForBears.Modules.Shared_Kernel;

namespace RollForBears.Modules.RpgContent.Contracts.DTOs;

public class CreateGameSystemRequestDto : ValidatableDtoBase
{
    [Required]
    [StringLength(64)]
    public string SystemKey { get; set; } = String.Empty;
    [Required]
    [StringLength(64)]
    public string Name { get; set; } = String.Empty;
    public string []  GenreSet { get; set; } = [];
    public string? Description { get; set; }
    public JsonElement? Settings { get; set; }
    public override (bool, string) IsValidDto()
    {
        // if it proves to be unneeded, remove the ValidatableDtoBase from here
        throw new NotImplementedException();
    }
}