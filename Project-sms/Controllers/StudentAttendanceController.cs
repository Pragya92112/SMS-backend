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
        
        [HttpPost("TakeAttendanceByDate")]
        public IActionResult TakeAttendanceByDate([FromBody] AttendanceByDateRequest request)
        {
            if (request == null || request.AttendanceRecords == null || request.AttendanceRecords.Count == 0)
                return BadRequest("Invalid attendance data.");


            var isAttendanceSubmitted = _attendanceDBH.IsAttendanceSubmitted(request.SectionId, request.AttendanceDate);

            if (isAttendanceSubmitted)
            {

                var existingAttendance = _attendanceDBH.GetAttendanceByDateAndSection(request.SectionId, request.AttendanceDate);
                return Conflict(new
                {
                    Message = "Attendance already submitted for this date. Please update the existing attendance.",
                    ExistingAttendance = existingAttendance
                });
            }


            var success = _attendanceDBH.AddAttendanceByDate(request.AttendanceRecords, request.AttendanceDate);

            if (success)
                return Ok(new { Message = "Attendance recorded successfully for the specified date." });

            return StatusCode(500, "An error occurred while saving attendance.");
        }


        [HttpGet("GetAttendanceBySectionAndDate")]
        public IActionResult GetAttendanceBySectionAndDate(int sectionId, DateTime attendanceDate)
        {
            if (sectionId <= 0)
                return BadRequest("Invalid Section ID.");

            if (attendanceDate == default)
                return BadRequest("Invalid Attendance Date.");

            var attendanceData = _attendanceDBH.GetAttendanceByDateAndSection(sectionId, attendanceDate);

            if (attendanceData == null || !attendanceData.Any())
                return NotFound("No attendance records found for the specified section and date.");

            return Ok(attendanceData);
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



        [HttpPut("UpdateStudentAttendance")]
        public IActionResult UpdateAttendanceBatch([FromBody] List<StudentAttendance> attendanceRecords)
        {
            if (attendanceRecords == null || attendanceRecords.Count == 0)
                return BadRequest("Invalid request data.");

            var success = _attendanceDBH.UpdateMultipleAttendance(attendanceRecords);

            if (success)
                return Ok(new { Message = "Attendance statuses updated successfully." });

            return StatusCode(500, "An error occurred while updating attendance records.");
        }


        [HttpGet("GetStudentAttendance/{enrollmentNumber}")]
        public IActionResult GetStudentAttendance(int enrollmentNumber)
        {
            if (enrollmentNumber <= 0)
                return BadRequest("Invalid enrollment number.");

            var attendanceRecords = _attendanceDBH.GetStudentAttendance(enrollmentNumber);

            if (attendanceRecords == null || attendanceRecords.Count == 0)
                return NotFound("No attendance records found for the specified student.");

            return Ok(attendanceRecords);
        }


        [HttpGet("GetStudentAttendanceSummary/{enrollmentNumber}")]
        public IActionResult GetStudentAttendanceSummary(int enrollmentNumber)
        {
            if (enrollmentNumber <= 0)
                return BadRequest("Invalid enrollment number.");

            var summary = _attendanceDBH.GetStudentAttendanceSummary(enrollmentNumber);

            if (summary == null)
                return NotFound("No attendance records found for the specified student.");

            return Ok(summary);
        }

        [HttpPost("GetStudentAttendanceByDateRange")]
        public IActionResult GetStudentAttendanceByDateRange([FromBody] AttendanceDateRangeRequest request)
        {
            if (request == null || request.EnrollmentNumber <= 0 || request.FromDate == default || request.ToDate == default)
                return BadRequest("Invalid request data.");

            if (request.FromDate > request.ToDate)
                return BadRequest("FromDate must be earlier than ToDate.");

            var records = _attendanceDBH.GetStudentAttendanceByDateRange(request.EnrollmentNumber, request.FromDate, request.ToDate);

            if (records == null || !records.Any())
                return NotFound("No attendance records found for the given range.");

            return Ok(records);
        }


        [HttpGet("Admin/GetSectionAttendanceByDate")]
        public IActionResult GetSectionAttendanceByDate(int sectionId, DateTime date)
        {
            if (sectionId <= 0 || date == default)
                return BadRequest("Invalid section ID or date.");

            var result = _attendanceDBH.GetAttendanceBySectionAndDate(sectionId, date);

            if (result == null || !result.Any())
                return NotFound("No attendance records found for the given section and date.");

            return Ok(result);
        }

        [HttpPost("Admin/GetSectionAttendanceByDateRange")]
        public IActionResult GetSectionAttendanceByDateRange([FromBody] SectionDateRangeRequest request)
        {
            if (request.SectionId <= 0 || request.FromDate == default || request.ToDate == default || request.FromDate > request.ToDate)
                return BadRequest("Invalid date range or section ID.");

            var result = _attendanceDBH.GetAttendanceBySectionAndRange(request.SectionId, request.FromDate, request.ToDate);

            if (result == null || !result.Any())
                return NotFound("No attendance records found for the given section and date range.");

            return Ok(result);
        }



        [HttpGet("Admin/GetDailyAttendanceSummary")]
        public IActionResult GetDailyAttendanceSummary(int sectionId, DateTime date)
        {
            if (sectionId <= 0 || date == default)
                return BadRequest("Invalid section ID or date.");

            var summary = _attendanceDBH.GetDailyAttendanceSummary(sectionId, date);

            return Ok(summary);
        }




        [HttpGet("Admin/GetWeeklyAttendanceSummary")]
        public IActionResult GetWeeklyAttendanceSummary()
        {
            var summary = _attendanceDBH.GetWeeklyAttendanceSummary();
            return Ok(summary);
        }



    }
}
