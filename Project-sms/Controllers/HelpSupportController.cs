using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Xml.Linq;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class HelpSupportController : ControllerBase
    {
        private readonly heplSupportDBH _help;

        public HelpSupportController(heplSupportDBH help)
        {
            _help = help;
        }

        [HttpGet("GetContacts")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT * FROM importantContact";
            var teachers = await _help.GetDataAsync(query);
            return Ok(teachers);
        }




        [HttpPost("CreatesdsStudents")]
        public async Task<IActionResult> AddStudent([FromBody] HelpSupport student)
        {
            if (student == null)
            {
                return BadRequest("Students data is null.");
            }

            string query = "INSERT INTO importantContact (name, work, mobilenumber, emailid) " +
                           "VALUES (@name, @work, @mobilenumber, @emailid)"; 

            var parameters = new Dictionary<string, object>
        {
            { "@name", student.Name },
            { "@work", student.Work },
            { "@mobilenumber", student.MobileNumber },
            { "@emailid", student.EmailId }
        };

            bool success = await _help.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Student added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the Student.");
            }
        }

        [HttpDelete("Delete_Students/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            string query = "DELETE FROM importantContact WHERE EnrollmentNo = @StudentId";
            var parameters = new Dictionary<string, object>
        {
            { "@StudentId", id }
        };

            bool success = await _help.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Student deleted successfully.");
            }
            else
            {
                return NotFound("Student not found.");
            }

        }



    }
}
