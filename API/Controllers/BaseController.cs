using Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {

        public BaseController()
        {

        }

        //public UserRes GetCurrentUser()
        //{
        //    return (UserRes)HttpContext.Items["User"];
        //}

        public int CurrentUserId
        {
            get
            {
                var user = (UserRes)HttpContext.Items["User"];
                return user.UserId;//user.Email

                //return 1;
            }
        }

        public UserRes CurrentUser
        {
            get
            {
                return (UserRes)HttpContext.Items["User"];
            }
        }
    }

}
