using McCollect.Domain.Entities.Users;

namespace McCollect.Application.DTOs.Admin
{
    public class DeactivateUsersDto
    {
        public required List<Guid> UserIds { get; init; }
        public UserStatus Status { get; init; } = UserStatus.Inactive;
    }
}
