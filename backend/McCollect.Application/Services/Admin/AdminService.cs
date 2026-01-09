using McCollect.Application.Interfaces.Admin;
using McCollect.Application.Interfaces.Auth;
using McCollect.Domain.Entities.Users;

namespace McCollect.Application.Services.Admin
{
    public class AdminService
    {
        private readonly IPdfService _pdfService;
        private readonly IUserRepository _userRepository;

        public AdminService(
            IPdfService pdfService,
            IUserRepository userRepository)
        {
            _pdfService = pdfService;
            _userRepository = userRepository;
        }

        public async Task<byte[]> GenerateUserPdfAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("Usuario no encontrado");

            return _pdfService.GenerateUserPdf(user);
        }
    }
}
