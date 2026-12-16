namespace RollForBears.Modules.Shared_Kernel;

public abstract class ValidatableDtoBase
{ 
    public abstract (bool, string) IsValidDto();
}