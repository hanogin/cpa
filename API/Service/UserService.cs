

using Api.Dtos;
using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Dtos.Authenticate;
using API.Helper.Config;
using API.Service.Interface;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ILogger = Serilog.ILogger;

namespace API.Service
{

    public class UserService : IUserService
    {
        private readonly CpaContext _context;
        private readonly AppSettingsSecret _configSecret;
        private readonly ILogger _logger;
        private readonly IDapperBaseRepository _con;

        public UserService(
        CpaContext context,
        IDapperBaseRepository dapper,
        IOptionsMonitor<AppSettingsSecret> configSecret,
        ILogger logger)
        {
            _configSecret = configSecret.CurrentValue;
            _logger = logger;
            _con = dapper;
            _context = context;
        }

        public AuthenticateResponse Authenticate(AuthenticateRequest model)
        {
            var user = _context.AppUsers.SingleOrDefault(x => x.EmailAddress == model.Email && x.Password == model.Password);

            // return null if user not found
            if (user == null) return null;

            // authentication successful so generate jwt token
            var token = generateJwtToken(user);

            return new AuthenticateResponse(user, token);
        }

        public UserRes GetById(int id)
        {
            var res = _context.AppUsers.Where(x => x.UserId == id).Select(x => new UserRes
            {
                UserId = id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.EmailAddress,
                UserRoleId = x.UserRoleId
            }).FirstOrDefault();

            //   var parameters = _context.ConfGloblaParamters
            //.Where(x => x.GlobalParameter == ConfGlobalParameter.ClientMasterId ||
            //            x.GlobalParameter == ConfGlobalParameter.AmazonS3AccessKey ||
            //            x.GlobalParameter == ConfGlobalParameter.AmazonS3SecreetKeyId)
            //.ToDictionary(x => x.GlobalParameter, x => x.GlobalParameterValue);

            //   if (parameters.TryGetValue(ConfGlobalParameter.ClientMasterId, out var clientMasterIdString))
            //   {
            //       res.ClientMasterId = Guid.Parse(clientMasterIdString);
            //   }

            //   parameters.TryGetValue(ConfGlobalParameter.AmazonS3AccessKey, out var amazonS3AccessKey);
            //   parameters.TryGetValue(ConfGlobalParameter.AmazonS3SecreetKeyId, out var amazonS3SecreetKeyId);

            //   res.AmazonS3AccessKey = amazonS3AccessKey;
            //   res.AmazonS3SecreetKeyId = amazonS3SecreetKeyId;


            return res;
        }


        //// helper methods
        private string generateJwtToken(AppUser user)
        {
            // generate token that is valid for 7 days
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configSecret.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("userId", user.UserId.ToString()) }),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
