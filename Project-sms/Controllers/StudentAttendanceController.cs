using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class StudentAttendanceController : ControllerBase
    {
        private readonly StudentAttendanceDBH _attendanceDBH;

        public StudentAttendanceController(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _attendanceDBH = new StudentAttendanceDBH(connectionString);
        }

        // Add Attendance
        [HttpPost("TakeAttendance")]
        public IActionResult TakeAttendance([FromBody] List<StudentAttendance> attendanceRecords)
        {
            if (attendanceRecords == null || attendanceRecords.Count == 0)
                return BadRequest("Invalid attendance data.");

            var success = _attendanceDBH.AddAttendance(attendanceRecords);

            if (success)
                return Ok(new { Message = "Attendence Recorded Successfully" });

            return StatusCode(500, "An error occurred while saving attendance.");
        }

        // Get Attendance by SectionId
        [HttpGet("GetAttendanceBySection/{sectionId}")]
        public IActionResult GetAttendanceBySection(int sectionId)
        {
            var attendanceList = _attendanceDBH.GetAttendanceBySection(sectionId);

            if (attendanceList == null || attendanceList.Count == 0)
                return NotFound("No attendance records found for the given section.");

            return Ok(attendanceList);
        }
    }
}
