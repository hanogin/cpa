using API.Dal.Entities;

namespace API.Dtos.Authenticate
{
    public class AuthenticateResponse
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Token { get; set; }
        public int UserRoleId { get; set; }


        public AuthenticateResponse(AppUser user, string token)
        {
            UserId = user.UserId;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Username = user.EmailAddress;
            Token = token;
            UserRoleId = user.UserRoleId;
        }
    }
}
