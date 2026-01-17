using LawPavillion.Api.Models;

namespace LawPavillion.Api.Services;

public interface ITokenService
{
    (string token, DateTime expiresAtUtc) CreateToken(User user);
}

