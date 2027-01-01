using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Events;
using RollForBears.Modules.Shared_Kernel.Exceptions;
using RollForBears.Modules.Users.Contracts.Api;
using RollForBears.Modules.Users.Contracts.DTOs;
using RollForBears.Modules.Users.Contracts.Enums;
using RollForBears.Modules.Users.Database;
using RollForBears.Modules.Users.Models;
using RollForBears.Modules.Users.Security;

namespace RollForBears.Modules.Users.Services;

internal sealed class UsersService : ValidatingServiceBase, IUsersApi
{
    private readonly UsersDbContext _dbContext;
    private readonly PasswordHasher _passwordHasher;
    private readonly JwtTokenGenerator _jwtTokenGenerator;
    private readonly RefreshTokenGenerator _refreshTokenGenerator;
    private readonly IEventBus _eventBus;
    
    private const long MaxFileSize = 3 * 1024 * 1024;
    private static readonly Dictionary<string, byte[]> AcceptedFileSignatures =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = [0xFF, 0xD8, 0xFF],
            [".jpeg"] = [0xFF, 0xD8, 0xFF],
            [".png"] =  [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]
        };
    
    public UsersService(UsersDbContext dbContext, PasswordHasher passwordHasher, JwtTokenGenerator jwtTokenGenerator,
        IEventBus eventBus, RefreshTokenGenerator refreshTokenGenerator)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenGenerator = refreshTokenGenerator;
        _eventBus = eventBus;
    }

    public async Task RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        var emailExists = await _dbContext.Accounts.AnyAsync(a => a.Email == request.Email, cancellationToken);
        if (emailExists)
        {
            throw new BadRequestException("Email already exists");
        }
        var usernameExist = await _dbContext.Accounts.AnyAsync(a => a.Username == request.Username, cancellationToken);
        if (usernameExist)
        {
            throw new BadRequestException("Username already exists");
        }
        ValidateDto(request);
        var hash = _passwordHasher.Hash(request.Password);
        var time = DateTime.UtcNow;
        var account = new Account
        {
            Uuid = Guid.NewGuid(),
            HashWord = hash,
            Email = request.Email,
            CreatedAt = DateOnly.FromDateTime(time),
            StatusChangedAt = time,
            Status = AccountStatus.Pending,
            Username = request.Username
        };
        var cosmetics = new AccountCosmetics
        {
            Account = account,
            AccountUuid = account.Uuid,
            BannerColor = "#FFFFFF",
            CosmeticUuid = Guid.NewGuid(),
            ProfilePicture = null
        };
        await _dbContext.Accounts.AddAsync(account, cancellationToken);
        await _dbContext.AccountCosmetics.AddAsync(cosmetics, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _eventBus.PublishAsync(new UserRegistered(Guid.NewGuid(), account.Uuid, time), cancellationToken);
    }

    public async Task<LoginResultDto> LoginAsync(LoginRequestDto request, string? tokenRequest, CancellationToken cancellationToken)
    {
        var account = await _dbContext.Accounts.SingleOrDefaultAsync(a => a.Username == request.Username, cancellationToken);

        if (account == null)
        {
            throw new UnauthorizedAccessCustomException("Username or password is incorrect");
        }

        var passwordCorrect = _passwordHasher.Verify(request.Password, account.HashWord);

        if (!passwordCorrect)
        {
            throw new UnauthorizedAccessCustomException("Username or password is incorrect");
        }

        switch (account.Status)
        {
            case AccountStatus.Suspended:
                throw new UnauthorizedAccessException("Account is currently suspended");
            case AccountStatus.Banned:
                throw new UnauthorizedAccessException("Account is banned");
            case AccountStatus.Pending:
                // TODO: possibly replace this
                account.Status = AccountStatus.Active;
                account.StatusChangedAt = DateTime.UtcNow;
                break;
            case AccountStatus.Active:
            default:
                break;
        }

        if (tokenRequest != null) {
           await LogoutAsync(tokenRequest, cancellationToken);
        }
        
        var jwtToken = _jwtTokenGenerator.Generate(account.Uuid, account.Username!);
        var refreshToken = _refreshTokenGenerator.Generate();
        
        await AddRefreshTokenToDb(refreshToken, account.Uuid, cancellationToken);
        // just in case, will delete if it turns to be redundant
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new LoginResultDto(account.Uuid, account.Username!, jwtToken, refreshToken);
    }

    public async Task<LoginResultDto> RefreshTokenAsync(string tokenRequest, CancellationToken cancellationToken)
    {
        var hash = _refreshTokenGenerator.Hash(tokenRequest);

        var refreshToken = await _dbContext.RefreshTokens.Include(rt => rt.Account)
            .SingleOrDefaultAsync(rt => rt.TokenHash == hash, cancellationToken);

        var currentTime = DateTime.UtcNow;
        if (refreshToken == null)
        {
            //TODO: what message to put here
            throw new UnauthorizedAccessCustomException("");
        }

        if (refreshToken.RevokedAt != null)
        {
            var listOfTokens = await _dbContext.RefreshTokens
                .Where(rt => rt.FamilyId == refreshToken.FamilyId && rt.RevokedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var token in listOfTokens)
            {
                token.RevokedAt = currentTime;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            //TODO: what message to put here
            throw new UnauthorizedAccessCustomException("");
        }

        if (refreshToken.ExpiresAt <= DateTime.UtcNow)
        {
            //TODO: what message to put here
            throw new UnauthorizedAccessCustomException("");
        }

        currentTime = DateTime.UtcNow;

        var newJwtToken = _jwtTokenGenerator.Generate(refreshToken.AccountId, refreshToken.Account.Username!);
        var newRefreshToken = _refreshTokenGenerator.Generate();
        var newTokenHash = _refreshTokenGenerator.Hash(newRefreshToken);

        var refreshTokenRecord = new RefreshToken
        {
            Uuid = Guid.NewGuid(),
            AccountId = refreshToken.AccountId,
            TokenHash = newTokenHash,
            CreatedAt = currentTime,
            ExpiresAt = currentTime.AddHours(48),
            RevokedAt = null,
            ReplacedByToken = null,
            FamilyId = refreshToken.FamilyId
        };

        refreshToken.RevokedAt = currentTime;
        refreshToken.ReplacedByTokenId = refreshTokenRecord.Uuid;

        await _dbContext.RefreshTokens.AddAsync(refreshTokenRecord, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var newLoginDto = new LoginResultDto(refreshToken.AccountId, refreshToken.Account.Username!,
            newJwtToken, newRefreshToken);

        return newLoginDto;
    }

    public async Task LogoutAsync(string tokenRequest, CancellationToken cancellationToken)
    {
        var tokenHash = _refreshTokenGenerator.Hash(tokenRequest);

        var familyUuid = await _dbContext.RefreshTokens
            .Where(rt => rt.TokenHash == tokenHash)
            .Select(rt => rt.FamilyId).FirstOrDefaultAsync(cancellationToken);

        var refreshToken = await _dbContext.RefreshTokens
            .Where(rt => rt.FamilyId == familyUuid && rt.RevokedAt == null)
            .FirstOrDefaultAsync(cancellationToken);

        if (refreshToken != null)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<string?> GetPlayerUsernameAsync(Guid playerUuid, CancellationToken cancellationToken)
    {
        return await _dbContext.Accounts.AsNoTracking().Where(a => a.Uuid == playerUuid)
            .Select(a => a.Username).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Dictionary<Guid, string>> GetUsernamesAsync(List<Guid> userUuids,
        CancellationToken cancellationToken)
    {
        var accounts = await _dbContext.Accounts.AsNoTracking()
            .Where(a => userUuids.Contains(a.Uuid))
            .ToListAsync(cancellationToken);
        return accounts.ToDictionary(a => a.Uuid, a => a.Username ?? "");
    }

    private async Task AddRefreshTokenToDb(string token, Guid accountId, CancellationToken cancellationToken)
    {
        var hash = _refreshTokenGenerator.Hash(token);
        var currentTime = DateTime.UtcNow;

        var refreshToken = new RefreshToken
        {
            Uuid = Guid.NewGuid(),
            AccountId = accountId,
            TokenHash = hash,
            FamilyId = Guid.NewGuid(),
            CreatedAt = currentTime,
            ExpiresAt = currentTime.AddHours(48),
            RevokedAt = null,
            ReplacedByToken = null
        };

        await _dbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProfileInfoDto> GetProfileInfoAsync(Guid userUuid, CancellationToken cancellationToken)
    {
        var username = await _dbContext.Accounts
            .AsNoTracking().Where(ac => ac.Uuid == userUuid)
            .Select(ac => ac.Username).FirstOrDefaultAsync(cancellationToken);
        if (username == null)
        {
            throw new NotFoundException("User not found");
        }
        var cosmetics = await GetProfileCosmeticsAsync(userUuid, cancellationToken);
        return new ProfileInfoDto
        {
            ProfileUuid = userUuid,
            Username = username,
            BannerColor = cosmetics.BannerColor,
            ProfilePicture = cosmetics.ProfilePicture
        };
    }

    public async Task<(bool, string)> IsFileValidAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return await Task.FromResult((false, "File is empty"));
        }
        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension))
        {
            return await Task.FromResult((false, "Missing extension"));
        }

        if (!AcceptedFileSignatures.TryGetValue(extension, out var signature))
        {
            return await Task.FromResult((false, "File signature not accepted"));
        }

        if (file.Length < signature.Length)
        {
            return await Task.FromResult((false, "Invalid file"));
        }
        
        var header = new byte[signature.Length];
        
        await using var stream = file.OpenReadStream();

        var totalRead = 0;

        while (totalRead < header.Length)
        {
            var bytesRead = await stream.ReadAsync(
                header.AsMemory(totalRead),
                cancellationToken);

            if (bytesRead == 0)
                return await Task.FromResult((false, "Invalid file"));

            totalRead += bytesRead;
        }

        if (header.SequenceEqual(signature))
        {
            return await Task.FromResult((true, ""));
        }
        
        return await Task.FromResult((false, "Invalid file"));
    }

    public async Task UploadProfilePictureAsync(Guid userUuid, IFormFile file, CancellationToken cancellationToken)
    {
        var fileValid = await IsFileValidAsync(file, cancellationToken);
        if (!fileValid.Item1)
        {
            throw new BadRequestException($"{fileValid.Item2}");
        }
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream, cancellationToken);
        if (memoryStream.Length > MaxFileSize)
        {
            // Fails if file is greater than 3 MB
            throw new BadRequestException("File too big");
        }
        var cosmetics = await _dbContext.AccountCosmetics
            .Where(ac => ac.AccountUuid == userUuid)
            .FirstOrDefaultAsync(cancellationToken);
        if (cosmetics == null)
        {
            throw new NotFoundException("User not found");
        }
        var bytes = memoryStream.ToArray();
        cosmetics.ProfilePicture = bytes;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangeBannerColorAsync(Guid userUuid, BannerColorDto hexcode, CancellationToken cancellationToken)
    {
        ValidateDto(hexcode);
        var cosmetics = await _dbContext.AccountCosmetics
            .Where(ac => ac.AccountUuid == userUuid)
            .FirstOrDefaultAsync(cancellationToken);
        if (cosmetics == null)
        {
            throw new NotFoundException("User not found");
        }
        cosmetics.BannerColor = hexcode.BannerColor;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangePasswordAsync(Guid userUuid, ChangePasswordDto passwordDto, CancellationToken cancellationToken)
    {
        ValidateDto(passwordDto);
        var account = await _dbContext.Accounts
            .Where(a => a.Uuid == userUuid)
            .FirstOrDefaultAsync(cancellationToken);
        if (account == null)
        {
            throw new NotFoundException("User not found");
        }

        if (!_passwordHasher.Verify(passwordDto.OldPassword, account.HashWord))
        {
            throw new UnauthorizedAccessException("Invalid password");
        }
        var hash = _passwordHasher.Hash(passwordDto.NewPassword);
        account.HashWord = hash;
        
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<byte[]?> GetProfilePictureAsync(Guid userUuid, CancellationToken cancellationToken)
    {
        await CheckIfUserExistsAsync(userUuid, cancellationToken);
        return await _dbContext.AccountCosmetics
            .AsNoTracking().Where(ac => ac.AccountUuid == userUuid)
            .Select(ac => ac.ProfilePicture)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ProfileCosmeticsDto> GetProfileCosmeticsAsync(Guid userUuid, CancellationToken cancellationToken)
    {
        var cosmetics = await _dbContext.AccountCosmetics
            .AsNoTracking().Where(ac => ac.AccountUuid == userUuid)
            .FirstOrDefaultAsync(cancellationToken);
        if (cosmetics == null)
        {
            throw new NotFoundException("User not found");
        }
        return new ProfileCosmeticsDto
        {
            BannerColor = cosmetics.BannerColor,
            ProfilePicture = cosmetics.ProfilePicture
        };
    }

    public async Task<List<ProfileInfoDto>> GetProfileInfosAsync(List<Guid> userUuids, CancellationToken cancellationToken)
    {
        var usernames = await GetUsernamesAsync(userUuids, cancellationToken);
        if (usernames == null || usernames.Count == 0)
        {
            throw new NotFoundException("Users not found");
        }
        var cosmetics = await _dbContext.AccountCosmetics
            .AsNoTracking().Where(ac => userUuids.Contains(ac.AccountUuid))
            .ToListAsync(cancellationToken);
        return cosmetics.Select(c => new ProfileInfoDto
        {
            ProfileUuid = c.AccountUuid,
            Username = usernames[c.AccountUuid],
            BannerColor = c.BannerColor,
            ProfilePicture = c.ProfilePicture
        }).ToList();
    }

    public async Task<Dictionary<Guid, UsernamePictureDto>> GetUsernamesAndPicturesAsync(List<Guid> userUuids, CancellationToken cancellationToken)
    {
        var usernames = await GetUsernamesAsync(userUuids, cancellationToken);
        var pfp = await GetProfilePicturesAsync(userUuids, cancellationToken);

        return userUuids.ToDictionary(id => id, id => new UsernamePictureDto
        {
            Username = usernames[id],
            ProfilePicture = pfp[id]
        });
    }

    public async Task<Dictionary<Guid, byte[]?>> GetProfilePicturesAsync(List<Guid> userUuids, CancellationToken cancellationToken)
    {
        return await _dbContext.AccountCosmetics.AsNoTracking()
            .Where(ac => userUuids.Contains(ac.AccountUuid))
            .ToDictionaryAsync(ac => ac.AccountUuid, ac => ac.ProfilePicture, cancellationToken);
    }


    public async Task CheckIfUserExistsAsync(Guid userUuid, CancellationToken cancellationToken,
        string errorMessage = "User not found")
    {
        var userExists = await _dbContext.Accounts.AsNoTracking()
            .AnyAsync(a => a.Uuid.Equals(userUuid), cancellationToken);
        if (!userExists)
        {
            throw new NotFoundException(errorMessage);
        }
    }
}