namespace RollForBears.Modules.Shared_Kernel.Exceptions;

public class UnauthorizedAccessCustomException(string message) : DomainException(message, 401)
{
    
}
