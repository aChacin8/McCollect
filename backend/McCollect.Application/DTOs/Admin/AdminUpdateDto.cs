using McCollect.Domain.Entities.Users;

namespace McCollect.Application.DTOs.Admin
{
    public class AdminUpdateUserDto
    {
        public Guid UserId { get; init; }

        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? PhoneNumber { get; init; }
        public string? Address { get; init; }

        public TimeSpan? WorkStartTime { get; init; }
        public TimeSpan? WorkEndTime { get; init; }

        public UserStatus? Status { get; init; }
        public bool? IsAdmin { get; init; }
    }
}
