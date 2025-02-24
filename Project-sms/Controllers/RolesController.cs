using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RoleDBH _roleDBH;

        public RolesController(RoleDBH roleDBH)
        {
            _roleDBH = roleDBH;
        }

        [HttpGet("Roles")]
        public IActionResult GetAllRoles()
        {
            var roles = _roleDBH.GetAllRoles();
            return Ok(roles);
        }

        [HttpPost("AddRoles")]
        public IActionResult AddRoles([FromBody] RoleModel roles)
        {
            _roleDBH.AddRoles(roles);
            return Ok(new { Message = "Role added successfully" });
        }


        [HttpDelete("DeleteRole/{RoleId}")]
        public IActionResult DeleteRoles(int RoleId)
        {
            _roleDBH.DeleteRoleById(RoleId);
            return Ok(new { Message = "Role row deleted successfully" });
        }

        [HttpGet("GetRoleByID/{RoleId}")]
        public IActionResult GetRolesRow(int RoleId)
        {
            var rolesRow = _roleDBH.GetRolesRowById(RoleId);
            if (rolesRow == null)
            {
                return NotFound(new { Message = "Roles row not found" });
            }
            return Ok(rolesRow);
        }


        [HttpPut("UpdateRole/{RoleId}")]
        public IActionResult UpdateRoles(int RoleId, [FromBody] RoleModel roles)
        {
            if (roles.RoleId != RoleId)
            {
                return BadRequest(new { Message = "Roles ID mismatch" });
            }

            _roleDBH.UpdateRoles(roles);
            return Ok(new { Message = "Roles row updated successfully" });
        }


    }
}
