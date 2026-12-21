using RollForBears.Modules.Sessions.Contracts.DTOs;

namespace RollForBears.Modules.Sessions.Contracts.Api;

public interface IGameplayApi
{
    Task<SessionGameInfoDto> GetSpecificSessionGameInfoAsync(Guid sessionGameUuid, CancellationToken cancellationToken);
    Task<List<SessionGameInfoDto>> GetSessionGameInfosAsync(Guid sessionUuid, CancellationToken cancellationToken);
    Task<int> GetAttendanceCountAsync(Guid userUuid, Guid sessionUuid, CancellationToken cancellationToken);
    Task<List<Guid>> GetAllAttendeesUuidsAsync(Guid sessionUuid, CancellationToken cancellationToken);
}