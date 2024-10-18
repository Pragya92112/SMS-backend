using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherNotificationController : ControllerBase
    {
        private readonly TeacherNotificationDBH _teacherNotificationDBH;

        public TeacherNotificationController(TeacherNotificationDBH teacherNotificationDBH)
        {
            _teacherNotificationDBH = teacherNotificationDBH;
        }

        [HttpGet("GetTeacherNotification")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT * FROM TeacherNotification";
            var notification = await _teacherNotificationDBH.GetDataAsync(query);
            return Ok(notification);
        }



        [HttpPost("CreateTeacherNotification")]
        public async Task<IActionResult> TeacherNotification([FromBody] CreateTeacherNotification teacherNotification)
        {
            if (teacherNotification == null)
            {
                return BadRequest("TeacherNotification data is null.");
            }

            string query = "INSERT INTO TeacherNotification (NotificationTopic, NotificationText) " +
                           "VALUES (@NotificationTopic,@NotificationText)";

            var parameters = new Dictionary<string, object>
        {
            { "@NotificationTopic", teacherNotification.NotificationTopic },
            { "@NotificationText", teacherNotification.NotificationText },
        };

            bool success = await _teacherNotificationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("TeacherNotification added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the TeacherNotification.");
            }
        }




        [HttpDelete("DeleteTeacherNotification/{id}")]
        public async Task<IActionResult> DeleteTeacherNotification(int id)
        {
            string query = "DELETE FROM TeacherNotification WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
        {
            { "@NotificationID", id }
        };

            bool success = await _teacherNotificationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("TeacherNotification deleted successfully.");
            }
            else
            {
                return NotFound("TeacherNotification not found.");
            }

        }





        [HttpGet("GetTeacherNotification/{id}")]
        public async Task<IActionResult> GetTeacherNotificationById(int id)
        {
            string query = "SELECT * FROM TeacherNotification WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
    {
        { "@NotificationID", id }
    };

            var teacher = await _teacherNotificationDBH.GetDataByIdAsync(query, parameters);

            if (teacher != null)
            {
                return Ok(teacher);
            }
            else
            {
                return NotFound("TeacherNotification not found.");
            }
        }


        [HttpPut("EditTeacherNotification/{id}")]
        public async Task<IActionResult> EditTeacherNotification(int id, [FromBody] CreateTeacherNotification teacherNotification)
        {
            if (teacherNotification == null)
            {
                return BadRequest("StudentNotification data is null.");
            }

            string query = "UPDATE TeacherNotification SET NotificationTopic = @NotificationTopic, NotificationText = @NotificationText WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
    {
        { "@NotificationTopic", teacherNotification.NotificationTopic },
        { "@NotificationText", teacherNotification.NotificationText },
        { "@NotificationID", id }
    };


            bool success = await _teacherNotificationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("TeacherNotification updated successfully.");
            }
            else
            {
                return NotFound("TeacherNotification not found.");
            }
        }
    }
}
