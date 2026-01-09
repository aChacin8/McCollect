using Microsoft.AspNetCore.Mvc;

using McCollect.Application.Interfaces.Auth;
using McCollect.Application.DTOs.Admin;
using McCollect.Application.DTOs.Auth;
using McCollect.Domain.Entities.Users;
using Microsoft.AspNetCore.Authorization;

namespace McCollect.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin")]
    public class UsersControllers : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersControllers(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto registerUserDto)
        {
            await _userService.RegisterUser(registerUserDto);
            return Ok(new
            {
                registerUserDto,
                message = "User registered succesfully"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto loginUserDto)
        {
            var token = await _userService.LoginUser(loginUserDto);
            return Ok(new
            {
                token,
                message = "User login succesfully"
            });
        }

        [Authorize]
        [HttpPatch("update-user")]
        public async Task<IActionResult> AdminUpdateUser(AdminUpdateUserDto adminUpdateUserDto)
        {
            var isAdminClaim = User.Claims.FirstOrDefault(c => c.Type == "isAdmin")?.Value;

            if (isAdminClaim != "True")
                return Forbid();

            await _userService.AdminUpdateUserAsync(adminUpdateUserDto);

            return Ok(new
            {
                message = "User updated by admin successfully"
            });
        }

        [Authorize]
        [HttpPatch("change-password")]
        public async Task<IActionResult> ChangePassword([FromHeader(Name = "Authorization")] string authorization, ChangePasswordDto changePasswordDto)
        {
            var token = authorization.Replace("Bearer ", "").Trim();

            await _userService.ChangePassword(token, changePasswordDto);

            return Ok(new
            {
                message = "Password changed successfully"
            });
        }

        [Authorize]
        [HttpPost("deactivate-users")]
        public async Task<IActionResult> DeactivateUsers(DeactivateUsersDto dto)
        {
            var isAdminClaim = User.Claims.FirstOrDefault(c => c.Type == "isAdmin")?.Value;

            if (string.IsNullOrEmpty(isAdminClaim) || !isAdminClaim.Equals("True", StringComparison.OrdinalIgnoreCase))
                return Forbid();


            await _userService.DeactivateUsersAsync(dto);

            return Ok(new
            {
                message = "Users deactivated successfully"
            });
        }
    }
}