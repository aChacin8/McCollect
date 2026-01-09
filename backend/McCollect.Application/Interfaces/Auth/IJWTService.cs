using McCollect.Application.DTOs.Auth;

namespace McCollect.Application.Interfaces.Auth
{
    public interface IJwtService
    {
        string GenerateToken (UserClaims userClaims);
        UserClaims VerifyToken (string token);
    }
}