namespace McCollect.Application.DTOs.Auth
{
    public class UserClaims
    {
        public Guid Id { get; init; }
        public string Email { get; init; } = default!;
        public bool IsAdmin { get; init; }
    }
}
