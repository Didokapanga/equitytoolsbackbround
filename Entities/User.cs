using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public bool IsActivate { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // public IEnumerable<UserRole> UserRoles { get; set; }

        // public IEnumerable<Session> Sessions { get; set; }

        public ICollection<CommunicationBatch> CommunicationBatches { get; set; }

        public UserResponse ToResponse(string token)
        {
            UserResponse response = new UserResponse();
            response.Id = UserId;
            response.Email = Email;
            response.Username = Username;
            response.CreatedAt = CreatedAt;
            response.IsActivate = IsActivate;
            response.FirstName = FirstName;
            response.LastName = LastName;
            response.Token = token;
            // response.Roles = UserRoles?.Select(x => x.Role.ToResponse())?.ToList() ?? new List<RoleResponse>();
            return response;
        }

        public UserResponse ToOtherResponse()
        {
            UserResponse response = new UserResponse();
            response.Id = UserId;
            response.Email = Email;
            response.Username = Username;
            response.CreatedAt = CreatedAt;
            response.IsActivate = IsActivate;
            response.FirstName = FirstName;
            response.LastName = LastName;
            // response.Roles = UserRoles?.Select(x => x.Role.ToResponse())?.ToList() ?? new List<RoleResponse>();
            return response;
        }

        public UserResponse ToMiniResponse()
        {
            UserResponse response = new UserResponse();
            response.Id = UserId;
            response.Email = Email;
            response.Username = Username;
            response.FirstName = FirstName;
            response.LastName = LastName;
            return response;
        }

    }

    public class UserResponse
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActivate { get; set; } = true;

        public string Token { get; set; }

        // public List<RoleResponse> Roles { get; set; }

    }

    public class UserRequest
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public int RoleId { get; set; }

        [Required]
        public string IP { get; set; }

        [Required]
        public string SessionToken { get; set; }

        public User ToUser()
        {
            User response = new User();
            response.Email = Email;
            response.Username = Username;
            if (FirstName != null) response.FirstName = FirstName;
            if (LastName != null) response.LastName = LastName;
            // response.UserRoles = new List<UserRole>() { new UserRole() { RoleId = RoleId } };
            return response;
        }

    }

    public class DirectoryUser
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }
    }

}