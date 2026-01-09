using McCollect.Domain.Entities.Users;

namespace McCollect.Application.DTOs.Admin
{
    public class SetWorkScheduleDto
    {
        public Guid UserId { get; init; }
        public TimeSpan WorkStartTime { get; init; }
        public TimeSpan WorkEndTime { get; init; }
    }
}


