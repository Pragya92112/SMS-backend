using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsNotificationController : ControllerBase
    {
        private readonly StudentsNotificationDBH _studentsNotificationDBH;

        public StudentsNotificationController(StudentsNotificationDBH studentsNotificationDBH)
        {
            _studentsNotificationDBH = studentsNotificationDBH;
        }

        [HttpGet("GetStudentNotification")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT * FROM StudentNotification";
            var notification = await _studentsNotificationDBH.GetDataAsync(query);
            return Ok(notification);
        }

        [HttpPost("Add StudentsNotification")]
        public IActionResult AddStudentsNotification([FromBody] StudentsNotification students)
        {
            _studentsNotificationDBH.AddStudentsNotification(students);
            return Ok(new { Message = "StudentsNotification added successfully" });
        }

        [HttpDelete("{NotificationID}")]
        public IActionResult DeleteStudentsNotification(int NotificationID)
        {
            _studentsNotificationDBH.DeleteStudentsNotificationById(NotificationID);
            return Ok(new { Message = "StudentsNotification row deleted successfully" });
        }



        [HttpGet("row/{NotificationID}")]
        public IActionResult GetStudentsNotificationRow(int NotificationID)
        {
            var students = _studentsNotificationDBH.GetStudentsNotificationRowById(NotificationID);
            if (students == null)
            {
                return NotFound(new { Message = "StudentsNotification row not found" });
            }
            return Ok(students);
        }


        [HttpPut("{NotificationID}")]
        public IActionResult UpdateStudentsNotification(int NotificationID, [FromBody] StudentsNotification students)
        {
            if (students.NotificationID != NotificationID)
            {
                return BadRequest(new { Message = "Question ID mismatch" });
            }

            _studentsNotificationDBH.UpdateStudentsNotification(students);
            return Ok(new { Message = "StudentsNotification row updated successfully" });
        }


    }
}
