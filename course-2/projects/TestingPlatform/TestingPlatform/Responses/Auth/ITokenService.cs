using TestingPlatform.Responses.Auth;

namespace TestingPlatform.Responses.Auth;

public interface ITokenService
{
    string CreateAccessToken(AuthResponse authResponse);
}