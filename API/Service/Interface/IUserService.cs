
using Api.Dtos;
using API.Dtos.Authenticate;

namespace API.Service.Interface
{
    public interface IUserService
    {
        AuthenticateResponse Authenticate(AuthenticateRequest model);
        UserRes GetById(int id);
    }
}
