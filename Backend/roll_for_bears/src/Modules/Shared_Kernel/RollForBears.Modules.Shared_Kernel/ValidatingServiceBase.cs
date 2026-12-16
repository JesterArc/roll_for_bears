using RollForBears.Modules.Shared_Kernel.Exceptions;

namespace RollForBears.Modules.Shared_Kernel;

public abstract class ValidatingServiceBase
{
    protected static void ValidateDto<T>(T dto) where T : ValidatableDtoBase
    {
        var isValid = dto.IsValidDto();
        if (!isValid.Item1)
        {
            throw new BadRequestException(isValid.Item2);
        }
    }
}