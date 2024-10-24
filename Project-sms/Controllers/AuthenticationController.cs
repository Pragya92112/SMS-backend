using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthHelper _authHelper;
        private readonly JwtTokenHelper _jwtTokenHelper;

        public AuthenticationController(AuthHelper authHelper, JwtTokenHelper jwtTokenHelper)
        {
            _authHelper = authHelper;
            _jwtTokenHelper = jwtTokenHelper;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel loginModel)
        {
            if (loginModel.EnrollmentNumber.HasValue && !string.IsNullOrEmpty(loginModel.Password))
            {

                if (_authHelper.ValidateStudent(loginModel.EnrollmentNumber.Value, loginModel.Password))
                {
                    var token = _jwtTokenHelper.GenerateToken(loginModel.EnrollmentNumber.Value, "Student");
                    return Ok(new
                    {
                        token,
                        id = loginModel.EnrollmentNumber.Value,
                        role = "Student"
                    });
                }

                else if (_authHelper.ValidateTeacher(loginModel.EnrollmentNumber.Value, loginModel.Password))
                {
                    var token = _jwtTokenHelper.GenerateToken(loginModel.EnrollmentNumber.Value, "Teacher");
                    return Ok(new
                    {
                        token,
                        id = loginModel.EnrollmentNumber.Value,
                        role = "Teacher"
                    });
                }

                else if (_authHelper.ValidateAdmin(loginModel.EnrollmentNumber.Value, loginModel.Password))
                {
                    var token = _jwtTokenHelper.GenerateToken(loginModel.EnrollmentNumber.Value, "Admin");
                    return Ok(new
                    {
                        token,
                        id = loginModel.EnrollmentNumber.Value,
                        role = "Admin"
                    });
                }
            }


            return Unauthorized(new { message = "Invalid login credentials" });
        }
    }
}