using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using McCollect.Application.Services.Admin;

namespace McCollect.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/files")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly AdminService _adminService;

        public FilesController(AdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("users/{id}/pdf")]
        public async Task<IActionResult> GetUserPdf(Guid id)
        {
            var pdfBytes = await _adminService.GenerateUserPdfAsync(id);

            return File(
                pdfBytes,
                "application/pdf",
                "user.pdf"
            );
        }
    }
}
