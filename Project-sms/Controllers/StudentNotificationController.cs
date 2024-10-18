using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentNotificationController : ControllerBase
    {
        private readonly StudentNotificationDBH _studentNotificationDBH;

        public StudentNotificationController(StudentNotificationDBH studentNotificationDBH)
        {
            _studentNotificationDBH = studentNotificationDBH;
        }

        [HttpGet("GetStudentNotification")]
        public async Task<IActionResult>GetTeachers()
        {
            string query = "SELECT * FROM StudentNotification";
            var notification = await _studentNotificationDBH.GetDataAsync(query);
            return Ok(notification);
        }



        [HttpPost("CreateStudentNotification")]
        public async Task<IActionResult> StudentNotification([FromBody] CreateStudentNotification studentNotification)
        {
            if (studentNotification == null)
            {
                return BadRequest("StudentNotification data is null.");
            }

            string query = "INSERT INTO StudentNotification (NotificationTopic, NotificationText) " +
                           "VALUES (@NotificationTopic,@NotificationText)";

            var parameters = new Dictionary<string, object>
        {
            { "@NotificationTopic", studentNotification.NotificationTopic },
            { "@NotificationText", studentNotification.NotificationText },
        };

            bool success = await _studentNotificationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("StudentNotification added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the StudentNotification.");
            }
        }




        [HttpDelete("DeleteStudentNotification/{id}")]
        public async Task<IActionResult>DeleteStudentNotification(int id)
        {
            string query = "DELETE FROM StudentNotification WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
        {
            { "@NotificationID", id }
        };

            bool success = await _studentNotificationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("StudentNotification deleted successfully.");
            }
            else
            {
                return NotFound("StudentNotification not found.");
            }

        }





        [HttpGet("GetStudentNotification/{id}")]
        public async Task<IActionResult>GetStudentNotificationById(int id)
        {
            string query = "SELECT * FROM StudentNotification WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
    {
        { "@NotificationID", id }
    };

            var teacher = await _studentNotificationDBH.GetDataByIdAsync(query, parameters);

            if (teacher != null)
            {
                return Ok(teacher);
            }
            else
            {
                return NotFound("StudentNotification not found.");
            }
        }


        [HttpPut("EditStudentNotification/{id}")]
        public async Task<IActionResult> EditStudentNotification(int id, [FromBody] CreateStudentNotification studentNotification)
        {
            if (studentNotification == null)
            {
                return BadRequest("StudentNotification data is null.");
            }

            string query = "UPDATE StudentNotification SET NotificationTopic = @NotificationTopic, NotificationText = @NotificationText WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
    {
        { "@NotificationTopic", studentNotification.NotificationTopic },
        { "@NotificationText", studentNotification.NotificationText },
        { "@NotificationID", id }
    };


            bool success = await _studentNotificationDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("StudentNotification updated successfully.");
            }
            else
            {
                return NotFound("StudentNotification not found.");
            }
        }
    }
}
