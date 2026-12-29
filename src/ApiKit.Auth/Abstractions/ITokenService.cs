using ApiKit.Auth.Models;

namespace ApiKit.Auth.Abstractions;

public interface ITokenService
{
    string CreateAccessToken(TokenUser user);
}