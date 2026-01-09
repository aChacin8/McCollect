using McCollect.Application.DTOs.Auth;
using McCollect.Application.DTOs.Admin;
using McCollect.Application.Services.Auth;

namespace McCollect.Application.Interfaces.Auth
{
    public interface IUserService
    {
        Task<string?> RegisterUser(RegisterUserDto registerUserDto);
        Task<string> LoginUser (LoginUserDto loginUserDto);
        Task<string?> GetByIdAsync(string token);
        Task <string?> UpdateUser (string token, UpdateUserDto updateUserDto);
        Task ChangePassword (string token, ChangePasswordDto changePasswordDto);
        Task DeactivateUsersAsync (DeactivateUsersDto deactivateUserDto);
        Task AdminUpdateUserAsync(AdminUpdateUserDto adminUpdateUserDto);
    }
}