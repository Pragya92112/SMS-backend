using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class teacherLeaveController : ControllerBase
    {
        private readonly LeaveApplicationDBH _leaveApplicationDBH;

        public teacherLeaveController(LeaveApplicationDBH leaveApplicationDBH)
        {
            _leaveApplicationDBH = leaveApplicationDBH;
        }

        [HttpGet("GetLeave")]
        public async Task<IActionResult> GetEmployees()
        {
            string query = "SELECT * FROM LeaveApplication";
            var employees = await _leaveApplicationDBH.GetDataAsync(query);
            return Ok(employees);
        }


        [HttpPost("CreateLeaveApplication")]
        public async Task<IActionResult> AddLeaveApplication([FromBody] LeaveApplication leave)
        {
            if (leave == null)
            {
                return BadRequest("LeaveApplication data is null.");
            }

            string query = "INSERT INTO LeaveApplication (LeaveType, FromDate, ToDate, LeaveDays, LeaveGround) " +
                           "VALUES (@LeaveType, @FromDate, @ToDate, @LeaveDays,@LeaveGround)";

            var parameters = new Dictionary<string, object>
        {
            { "@LeaveType", leave.LeaveType },
            { "@FromDate", leave.FromDate },
            { "@ToDate", leave.ToDate },
            { "@LeaveDays", leave.LeaveDays },
            { "@LeaveGround", leave.LeaveGround },
            };

            bool success = await _leaveApplicationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("LeaveApplication added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the LeaveApplication.");
            }
        }



        [HttpDelete("DeleteLeaveApplication/{id}")]
        public async Task<IActionResult> DeleteLeaveApplication(int id)
        {
            string query = "DELETE FROM LeaveApplication WHERE LeaveID = @LeaveID";
            var parameters = new Dictionary<string, object>
        {
            { "@LeaveID", id }
        };

            bool success = await _leaveApplicationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("LeaveApplication deleted successfully.");
            }
            else
            {
                return NotFound("LeaveApplication not found.");
            }

        }

        [HttpGet("GetLeaveApplication/{id}")]
        public async Task<IActionResult> GetLeaveApplicationById(int id)
        {
            string query = "SELECT * FROM LeaveApplication WHERE LeaveID = @LeaveID";
            var parameters = new Dictionary<string, object>
    {
        { "@LeaveID", id }
    };

            var LeaveApplication = await _leaveApplicationDBH.GetDataByIdAsync(query, parameters);

            if (LeaveApplication != null)
            {
                return Ok(LeaveApplication);
            }
            else
            {
                return NotFound("LeaveApplication not found.");
            }
        }

        [HttpPut("EditLeaveApplication/{id}")]
        public async Task<IActionResult> EditLeaveApplication(int id, [FromBody] LeaveApplication Student)
        {
            if (Student == null)
            {
                return BadRequest("LeaveApplication data is null.");
            }

            string query = "UPDATE LeaveApplication SET LeaveType = @LeaveType, FromDate = @FromDate, ToDate = @ToDate," +
                " LeaveDays = @LeaveDays, LeaveGround = @LeaveGround WHERE LeaveID = @LeaveID";
            var parameters = new Dictionary<string, object>
    {
        { "@LeaveType", Student.LeaveType },
        { "@FromDate", Student.FromDate },
        { "@ToDate", Student.ToDate },
        { "@LeaveDays", Student.LeaveDays },
        { "@LeaveGround", Student.LeaveGround },
        { "@LeaveID", id }
    };


            bool success = await _leaveApplicationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("_leaveApplication updated successfully.");
            }
            else
            {
                return NotFound("_leaveApplication not found.");
            }
        }


    }
}
