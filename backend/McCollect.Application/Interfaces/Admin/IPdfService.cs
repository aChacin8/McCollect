using McCollect.Domain.Entities.Users;

namespace McCollect.Application.Interfaces.Admin
{
	public interface IPdfService
	{
		byte[] GenerateUserPdf(User user);
	}
}