using McCollect.Application.DTOs.Auth;
using McCollect.Application.DTOs.Admin;
using McCollect.Application.Interfaces.Auth;
using McCollect.Domain.Entities.Users;

namespace McCollect.Application.Services.Auth
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository; 
        private readonly IPasswordHasher _passwordHash;
        private readonly IJwtService _jwtService;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHash, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordHash = passwordHash;
            _jwtService = jwtService; 
        }

        public async Task<string?>RegisterUser(RegisterUserDto registerUserDto)
        {
            var existing = await _userRepository.GetByEmailAsync(registerUserDto.Email);

            if(existing != null)
                throw new Exception ("Email already exists");

            var hashedPassword = _passwordHash.HashPassword(registerUserDto.Password);

            var user = new User (registerUserDto.FirstName, registerUserDto.LastName, registerUserDto.Email, hashedPassword, registerUserDto.PhoneNumber, registerUserDto.Address, registerUserDto.Status, registerUserDto.WorkStartTime, registerUserDto.WorkEndTime, registerUserDto.IsAdmin );

            await _userRepository.AddAsync(user);

            return user.ToString();
        }

        public async Task<string> LoginUser (LoginUserDto loginUserDto)
        {
            var user = await _userRepository.GetByEmailAsync(loginUserDto.Email);

            if(user == null)
                throw new UnauthorizedAccessException ("Invalid Credentials");

            var isValid = _passwordHash.VerifyPassword(loginUserDto.Password, user.PasswordHash);

            if(!isValid)
                throw new UnauthorizedAccessException ("Invalid Credentials");

            if (!user.IsActive())
                throw new UnauthorizedAccessException("User is inactive");

            if (!user.IsWithinWorkingHours(DateTime.Now))
                throw new UnauthorizedAccessException("Outside working hours");

            var identity = new UserClaims
            {
                Id = user.Id,
                Email = user.Email,
                IsAdmin = user.IsAdmin
            };
            return _jwtService.GenerateToken(identity);
        }

        public async Task<string?> GetByIdAsync(string token)
        {
            var claims = _jwtService.VerifyToken(token);

            var user = await _userRepository.GetByIdAsync(claims.Id);
            if (user == null)
                throw new Exception("User not found");

            return user.ToString();
        }

        public async Task <string?> UpdateUser(string token, UpdateUserDto updateUserDto)
        {
            var claims = _jwtService.VerifyToken(token);

            var user = await _userRepository.GetByIdAsync(claims.Id);

            if(user == null)
                throw new Exception ("User not found");
            
            var isValidPassword = _passwordHash.VerifyPassword(updateUserDto.CurrentPassword!, user.PasswordHash);
            if (!isValidPassword)
                throw new UnauthorizedAccessException ("Invalid Password");

            if (!string.IsNullOrWhiteSpace(updateUserDto.FirstName))
                user.UpdateFirstName(updateUserDto.FirstName);
            
            if (!string.IsNullOrWhiteSpace(updateUserDto.LastName))
                user.UpdateLastName(updateUserDto.LastName);

            if (!string.IsNullOrWhiteSpace(updateUserDto.PhoneNumber))
                user.UpdatePhoneNumber(updateUserDto.PhoneNumber);

            if (!string.IsNullOrWhiteSpace(updateUserDto.Address))
                user.UpdateAddress(updateUserDto.Address);

            if (!string.IsNullOrWhiteSpace(updateUserDto.NewPassword))
            {
                if (user.Status == UserStatus.ChangePassword)
                    throw new InvalidOperationException("Status Changed. Update your password using ChangePassword flow");

                var newPasswordHash = _passwordHash.HashPassword(updateUserDto.NewPassword);
                user.UpdatePassword(newPasswordHash);
            }

            await _userRepository.UpdateAsync(user);

            return user.ToString();
        }

        //Funciones de Admin

        public async Task AdminUpdateUserAsync(AdminUpdateUserDto adminUpdateUserDto)
        {
            var user = await _userRepository.GetByIdAsync(adminUpdateUserDto.UserId);
            if (user == null)
                throw new Exception("User not found");

            if (!string.IsNullOrWhiteSpace(adminUpdateUserDto.FirstName))
                user.UpdateFirstName(adminUpdateUserDto.FirstName);

            if (!string.IsNullOrWhiteSpace(adminUpdateUserDto.LastName))
                user.UpdateLastName(adminUpdateUserDto.LastName);

            if (!string.IsNullOrWhiteSpace(adminUpdateUserDto.PhoneNumber))
                user.UpdatePhoneNumber(adminUpdateUserDto.PhoneNumber);

            if (!string.IsNullOrWhiteSpace(adminUpdateUserDto.Address))
                user.UpdateAddress(adminUpdateUserDto.Address);

            if (adminUpdateUserDto.WorkStartTime.HasValue && adminUpdateUserDto.WorkEndTime.HasValue)
                user.UpdateWorkSchedule(adminUpdateUserDto.WorkStartTime.Value, adminUpdateUserDto.WorkEndTime.Value);

            if (adminUpdateUserDto.Status.HasValue)
                user.ChangeStatus(adminUpdateUserDto.Status.Value);

            if (adminUpdateUserDto.IsAdmin.HasValue)
                user.SetAdmin(adminUpdateUserDto.IsAdmin.Value);

            await _userRepository.UpdateAsync(user);
        }

        public async Task ChangePassword (string token, ChangePasswordDto changePasswordDto)
        {
            var claims = _jwtService.VerifyToken(token);

            var user = await _userRepository.GetByIdAsync(claims.Id);
            if (user == null)
                throw new Exception("User not found");

            if (user.Status != UserStatus.ChangePassword)
                throw new InvalidOperationException("Password change not allowed");

            var newPasswordHash = _passwordHash.HashPassword(changePasswordDto.NewPassword);
            user.UpdatePassword(newPasswordHash);
            user.CompletePasswordChange();

            await _userRepository.UpdateAsync(user);
        }

        public async Task DeactivateUsersAsync (DeactivateUsersDto deactivateUserDto)
        {
            foreach (var userId in deactivateUserDto.UserIds)
            {
                await _userRepository.DeactivateUserAsync(userId);
            }
        }
    }
}