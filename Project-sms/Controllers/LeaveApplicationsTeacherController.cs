using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    public class LeaveApplicationsTeacherController : ControllerBase
    {
        private readonly LeaveApplicationsTeacherDBH _leaveApplicationsTeacherDBH;

        public LeaveApplicationsTeacherController (LeaveApplicationsTeacherDBH leaveApplicationsTeacherDBH)
        {
            _leaveApplicationsTeacherDBH = leaveApplicationsTeacherDBH;
        }

        [HttpGet("LeaveApplicationsTeacher/{TeacherId}")]
        public IActionResult GetLeaveApplicationsTeacherByTeacherId(int TeacherId)
        {
            var applicationsTeachers = _leaveApplicationsTeacherDBH.GetLeaveApplicationsTeacherByTeacherId(TeacherId);
            return Ok(applicationsTeachers);
        }


        [HttpGet("RowLeaveApplicationsTeacher/{LeaveID}")]
        public IActionResult GetLeaveApplicationsTeacherRowById(int LeaveID)
        {
            var applicationsTeacher = _leaveApplicationsTeacherDBH.GetLeaveApplicationsTeacherRowById(LeaveID);
            if (applicationsTeacher == null)
            {
                return NotFound(new { Message = "LeaveApplicationsTeacher row not found" });
            }
            return Ok(applicationsTeacher);
        }


        [HttpPost("Add LeaveApplicationsTeacher")]
        public IActionResult AddLeaveApplicationsTeacher([FromBody] CreateLeaveApplicationsTeacher createLeaveApplications)
        {
            _leaveApplicationsTeacherDBH.AddLeaveApplicationsTeacher(createLeaveApplications);
            return Ok(new { Message = "LeaveApplicationsTeacher added successfully" });
        }



        [HttpDelete("DeleteLeaveApplicationsTeacher/{LeaveID}")]
        public IActionResult DeleteLeaveApplicationsTeacherById(int LeaveID)
        {
            _leaveApplicationsTeacherDBH.DeleteLeaveApplicationsTeacherById(LeaveID);
            return Ok(new { Message = "LeaveApplicationsTeacher row deleted successfully" });
        }


        [HttpPut("UpdateLeaveApplicationsTeacher{LeaveID}")]
        public IActionResult UpdateLeaveApplicationsTeacher(int LeaveID, [FromBody] CreateLeaveApplicationsTeacher createLeaveApplications)
        {
            if (createLeaveApplications.LeaveID != LeaveID)
            {
                return BadRequest(new { Message = "LeaveApplicationsTeacher ID mismatch" });
            }

            _leaveApplicationsTeacherDBH.UpdateLeaveApplicationsTeacher(createLeaveApplications);
            return Ok(new { Message = "LeaveApplicationsTeacher row updated successfully" });
        }




    }
}
