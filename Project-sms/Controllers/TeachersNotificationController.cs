using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersNotificationController : ControllerBase
    {
        private readonly TeachersNotificationDBH _teachersNotificationDBH;

        public TeachersNotificationController(TeachersNotificationDBH teachersNotificationDBH)
        {
            _teachersNotificationDBH = teachersNotificationDBH;
        }

        [HttpGet("GetTeachersNotification")]
        public async Task<IActionResult>GetTeachers()
        {
            string query = "SELECT * FROM TeacherNotification";
            var notification = await _teachersNotificationDBH.GetDataAsync(query);
            return Ok(notification);
        }

        [HttpPost("Add TeachersNotification")]
        public IActionResult AddTeachersNotification([FromBody] TeachersNotification teachers)
        {
            _teachersNotificationDBH.AddTeachersNotification(teachers);
            return Ok(new { Message = "TeachersNotification added successfully" });
        }

        [HttpDelete("{NotificationID}")]
        public IActionResult DeleteStudentsNotification(int NotificationID)
        {
            _teachersNotificationDBH.DeleteTeachersNotificationById(NotificationID);
            return Ok(new { Message = "TeachersNotification row deleted successfully" });
        }



        [HttpGet("row/{NotificationID}")]
        public IActionResult GetStudentsNotificationRow(int NotificationID)
        {
            var teachers = _teachersNotificationDBH.GetTeachersNotificationRowById(NotificationID);
            if (teachers == null)
            {
                return NotFound(new { Message = "TeachersNotification row not found" });
            }
            return Ok(teachers);
        }


        [HttpPut("{NotificationID}")]
        public IActionResult UpdateTeachersNotification(int NotificationID, [FromBody] TeachersNotification teachers)
        {
            if (teachers.NotificationID != NotificationID)
            {
                return BadRequest(new { Message = "TeachersNotification ID mismatch" });
            }

            _teachersNotificationDBH.UpdateTeachersNotification(teachers);
            return Ok(new { Message = "TeachersNotification row updated successfully" });
        }

    }
}
