using RinconIndie.Domain.Users;

namespace RinconIndie.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}