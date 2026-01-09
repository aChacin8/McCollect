using McCollect.Domain.Entities.Users;

namespace McCollect.Application.DTOs.Auth
{
    public class RegisterUserDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public string?  PhoneNumber { get; set; }
        public string? Address { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Active;
        public TimeSpan WorkStartTime { get; set; }
        public TimeSpan WorkEndTime { get; set; }
        public Boolean IsAdmin { get; set; } = false;
    }
}