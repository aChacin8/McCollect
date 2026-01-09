using McCollect.Domain.Entities.Users;

namespace McCollect.Application.DTOs.Admin
{
    public class ChangePasswordDto
    {
        public string NewPassword { get; set; } = null!;
    }
}
