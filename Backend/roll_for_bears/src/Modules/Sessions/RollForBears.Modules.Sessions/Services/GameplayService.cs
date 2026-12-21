using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Sessions.Contracts.Api;
using RollForBears.Modules.Sessions.Contracts.DTOs;
using RollForBears.Modules.Sessions.Database;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Exceptions;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Sessions.Services;

public class GameplayService : ValidatingServiceBase, IGameplayApi
{
    private readonly SessionsDbContext _dbContext;
    private readonly IUsersApi _usersApi;

    public GameplayService(SessionsDbContext dbContext, IUsersApi usersApi)
    {
        _dbContext = dbContext;
        _usersApi = usersApi;
    }
    
    public async Task<SessionGameInfoDto> GetSpecificSessionGameInfoAsync(Guid sessionGameUuid, CancellationToken cancellationToken)
    {
        var sessionGame = await _dbContext.SessionGames
            .Where(g => g.SessionGameUuid == sessionGameUuid)
            .FirstOrDefaultAsync(cancellationToken);
        
        if (sessionGame == null)
        {
            throw new NotFoundException("Session game not found");
        }

        var result = new SessionGameInfoDto
        {
            StartedAt = sessionGame.StartedAt,
            EndedAt = sessionGame.EndedAt,
        };

        var attendees = JsonSerializer.Deserialize<List<SessionAttendeeDto>>(sessionGame.Attendance)
            ?.Select(v => new SessionAttendanceDto {
                UserUuid = v.UserUuid,
                PlayerRole = v.PlayerRole
            }).ToList() ?? [];
        
        var usernames = await _usersApi.GetUsernamesAsync(
            attendees.Select(a => a.UserUuid).ToList(), cancellationToken);
        attendees.ForEach(att => att.Username = usernames.GetValueOrDefault(att.UserUuid, ""));
        result.Attendance = attendees;
        return result;
    }

    public async Task<List<SessionGameInfoDto>> GetSessionGameInfosAsync(Guid sessionUuid, CancellationToken cancellationToken)
    {
        var check = await _dbContext.Sessions.Where(s => s.Uuid == sessionUuid)
            .FirstOrDefaultAsync(cancellationToken);
        if (check == null)
        {
            throw new NotFoundException("Session not found");
        }
        
        var sessionGames = await _dbContext.SessionGames
            .Where(g => g.SessionUuid == sessionUuid)
            .ToListAsync(cancellationToken);

        var playerUuids = await GetAllAttendeesUuidsAsync(sessionUuid, cancellationToken);
        
        var usernames = await _usersApi.GetUsernamesAsync(playerUuids, cancellationToken);
        
        var result = new List<SessionGameInfoDto>();
        
        foreach (var sessionGame in sessionGames)
        {
            var temp = new SessionGameInfoDto
            {
                StartedAt = sessionGame.StartedAt,
                EndedAt = sessionGame.EndedAt
            };
            var list = JsonSerializer.Deserialize<List<SessionAttendeeDto>>(sessionGame.Attendance)
                ?.Select(v => new SessionAttendanceDto
                {
                    UserUuid = v.UserUuid,
                    PlayerRole = v.PlayerRole,
                    Username = usernames.GetValueOrDefault(v.UserUuid, "")
                }).ToList() ?? [];
            temp.Attendance = list;
            result.Add(temp);
        }

        return result;
    }

    public async Task<int> GetAttendanceCountAsync(Guid userUuid, Guid sessionUuid, CancellationToken cancellationToken)
    {
        const string querry = """
                              WITH support as (SELECT count(*) as appearance,
                              jsonb_path_query(attendance, '$[*].user_uuid')::text "user_uuid"
                              FROM gameplay.session_game where session_details_uuid = @session_uuid group by "user_uuid") 
                              Select appearance from support where user_uuid = @user_uuid
                              """;
        
        var conn = _dbContext.Database.GetDbConnection();
        await using var command = conn.CreateCommand();
        command.CommandText = querry;
        
        var param = command.CreateParameter();
        param.ParameterName = "@session_uuid";
        param.Value = sessionUuid;
        command.Parameters.Add(param);
        
        var param2 = command.CreateParameter();
        param2.ParameterName = "@user_uuid";
        param2.Value = "\"" + userUuid + "\"";
        command.Parameters.Add(param2);
        
        if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync(cancellationToken);
        
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var result = 0;
        while (await reader.ReadAsync(cancellationToken))
        {
            result = reader.GetInt32(0);
        }
        if (conn.State != System.Data.ConnectionState.Closed) await conn.CloseAsync();
        return result;
    }

    public async Task<List<Guid>> GetAllAttendeesUuidsAsync(Guid sessionUuid, CancellationToken cancellationToken)
    {

        const string querry = """
                              SELECT DISTINCT jsonb_path_query(attendance, '$[*].user_uuid')::text "user_uuid" 
                              FROM gameplay.session_game where session_details_uuid = @session_uuid
                              """;
        
        var conn = _dbContext.Database.GetDbConnection();
        await using var command = conn.CreateCommand();
        command.CommandText = querry;
        
        var param = command.CreateParameter();
        param.ParameterName = "@session_uuid";
        param.Value = sessionUuid;
        command.Parameters.Add(param);
        
        if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync(cancellationToken);
        
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var result = new List<Guid>();
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(Guid.TryParse(reader.GetString(0).Replace("\"", ""), out var guid) ? guid : Guid.Empty);
        }
        
        if (conn.State != System.Data.ConnectionState.Closed) await conn.CloseAsync();
        return result;
    }
}