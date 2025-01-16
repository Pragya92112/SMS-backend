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
                string role = null;

                if (_authHelper.ValidateStudent(loginModel.EnrollmentNumber.Value, loginModel.Password))
                {
                    role = "Student";
                }
                else if (_authHelper.ValidateTeacher(loginModel.EnrollmentNumber.Value, loginModel.Password))
                {
                    role = "Teacher";
                }
                else if (_authHelper.ValidateAdmin(loginModel.EnrollmentNumber.Value, loginModel.Password))
                {
                    role = "Admin";
                }

                if (role != null)
                {
                    var token = _jwtTokenHelper.GenerateToken(loginModel.EnrollmentNumber.Value, role);
                    var refreshToken = _jwtTokenHelper.GenerateRefreshToken();

                    // Save the refresh token
                    _authHelper.SaveRefreshToken(loginModel.EnrollmentNumber.Value, role, refreshToken, DateTime.Now.AddDays(7));

                    return Ok(new
                    {
                        token,
                        refreshToken,
                        id = loginModel.EnrollmentNumber.Value,
                        role
                    });
                }
            }

            return Unauthorized(new { message = "Invalid login credentials" });
        }





        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshTokenModel refreshModel)
        {
            if (refreshModel == null || refreshModel.EnrollmentNumber == 0 || string.IsNullOrEmpty(refreshModel.RefreshToken))
            {
                return BadRequest(new { message = "Invalid request" });
            }

            var userId = refreshModel.EnrollmentNumber;

            // Validate the provided refresh token
            if (_authHelper.ValidateRefreshToken(refreshModel.RefreshToken, userId))
            {
                // Generate new tokens
                var newAccessToken = _jwtTokenHelper.GenerateToken(userId, "Student"); // Pass appropriate role here
                var newRefreshToken = _jwtTokenHelper.GenerateRefreshToken();

                // Revoke the old refresh token and save the new one
                _authHelper.RevokeRefreshToken(refreshModel.RefreshToken);
                _authHelper.SaveRefreshToken(userId, "Student", newRefreshToken, DateTime.Now.AddDays(7));

                return Ok(new
                {
                    accessToken = newAccessToken,
                    refreshToken = newRefreshToken
                });
            }

            return Unauthorized(new { message = "Invalid or expired refresh token" });
        }


    }
}