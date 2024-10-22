using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class StudentAuthController : ControllerBase
    {
        private readonly StudentAuthHelper _authHelper;
        private readonly JwtTokenHelper _jwtTokenHelper;

        public StudentAuthController(StudentAuthHelper authHelper, JwtTokenHelper jwtTokenHelper)
        {
            _authHelper = authHelper;
            _jwtTokenHelper = jwtTokenHelper;
        }

        [HttpPost("StudentLogin")]
        public IActionResult Login([FromBody] StudentLogin loginModel)
        {
            if (_authHelper.ValidateUser(loginModel.StudentID, loginModel.Password))
            {
                var token = _jwtTokenHelper.GenerateToken(loginModel.StudentID);
                return Ok(new { token });
            }
            return Unauthorized();
        }
    }
}
