namespace McCollect.Domain.Entities.Users
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public string? PhoneNumber { get; private set; }
        public string? Address { get; private set; }
        public TimeSpan WorkStartTime { get; private set; }
        public TimeSpan WorkEndTime { get; private set; }
        
        public UserStatus Status { get; set; } = UserStatus.Active;
                
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? DeactivatedAt { get; private set; }

        public bool IsAdmin { get; private set; } = false;

        private User() { }

        public User(string firstName, string lastName, string email, string passwordHash, string? phoneNumber, string? address, UserStatus status, TimeSpan workStartTime, TimeSpan workEndTime, Boolean isAdmin)
        {
            Id = Guid.NewGuid();   
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            PhoneNumber = phoneNumber;
            Address = address;
            Status = status;
            WorkStartTime = workStartTime;
            WorkEndTime = workEndTime;
            IsAdmin = isAdmin;
        }

        public void UpdateFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new Exception("First Name is required");  
            
            FirstName = firstName;
        }

        public void UpdateLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
                throw new Exception("First Name is required");  
            
            LastName = lastName;
        }

        public void UpdatePhoneNumber (string? phoneNumber) => PhoneNumber = phoneNumber;
        public void UpdateAddress (string? address) => Address = address;
        public void UpdatePassword (string newPassword) => PasswordHash = newPassword;

        public bool IsActive()
        {
            return Status == UserStatus.Active;
        }

        public bool IsWithinWorkingHours(DateTime now)
        {
            var currentTime = now.TimeOfDay;
            return currentTime >= WorkStartTime && currentTime <= WorkEndTime;
        }

        public bool CanLogin(DateTime now)
        {
            return IsActive() && IsWithinWorkingHours(now);
        }

        public void UpdateWorkSchedule(TimeSpan start, TimeSpan end)
        {
            if (start >= end)
                throw new ArgumentException("Invalid work schedule");

            WorkStartTime = start;
            WorkEndTime = end;
        }

        public void ChangeStatus(UserStatus status)
        {
            Status = status;

            if (status == UserStatus.Inactive)
            {
                DeactivatedAt = DateTime.UtcNow;
            }
            else
            {
                DeactivatedAt = null;
            }
        }

        public void SetAdmin(bool isAdmin)
        {
            IsAdmin = isAdmin;
        }

        public void CompletePasswordChange()
        {
            if (Status != UserStatus.ChangePassword)
                throw new InvalidOperationException("User status is not set to ChangePassword");
            Status = UserStatus.Active;
        }

        public void Deactivate()
        {
            Status = UserStatus.Inactive;
            DeactivatedAt = DateTime.UtcNow;
        }
    }
}