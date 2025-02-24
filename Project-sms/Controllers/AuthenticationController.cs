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
            if (!string.IsNullOrEmpty(loginModel.Identifier) && !string.IsNullOrEmpty(loginModel.Password))
            {
                if (_authHelper.ValidateUser(loginModel.Identifier, loginModel.Password, out string role, out int userId))
                {
                    var token = _jwtTokenHelper.GenerateToken(userId, role);
                    var refreshToken = _jwtTokenHelper.GenerateRefreshToken();

                    // Save the refresh token
                    _authHelper.SaveRefreshToken(userId, role, refreshToken, DateTime.Now.AddDays(7));

                    return Ok(new
                    {
                        token,
                        refreshToken,
                        id = userId,
                        role
                    });
                }
            }

            return Unauthorized(new { message = "Invalid login credentials" });
        }



        [HttpPost("create-role")]
        public IActionResult CreateRole([FromBody] RoleModel roleModel)
        {
            _authHelper.CreateRole(roleModel.RoleName);
            return Ok(new { message = "Role created successfully" });
        }

        [HttpPost("assign-role")]
        public IActionResult AssignRole([FromBody] AssignRoleModel assignRoleModel)
        {
            _authHelper.AssignRoleToAdmin(assignRoleModel.AdminId, assignRoleModel.RoleId);
            return Ok(new { message = "Role assigned successfully" });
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