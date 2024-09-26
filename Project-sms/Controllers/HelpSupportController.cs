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




        [HttpPost("CreateImportantContacts")]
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

        [HttpDelete("DeleteContacts/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            string query = "DELETE FROM importantContact WHERE id = @Id";
            var parameters = new Dictionary<string, object>
        {
            { "@Id", id }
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

        [HttpGet("GetContacts/{id}")]
        public async Task<IActionResult> GetContactsById(int id)
        {
            string query = "SELECT * FROM importantContact WHERE id = @ContactsId";
            var parameters = new Dictionary<string, object>
    {
        { "@ContactsId", id }
    };

            var contacts = await _help.GetDataByIdAsync(query, parameters);

            if (contacts != null)
            {
                return Ok(contacts);
            }
            else
            {
                return NotFound("contacts not found.");
            }
        }


        [HttpPut("EditContacts/{id}")]
        public async Task<IActionResult> EditContacts(int id, [FromBody] HelpSupport Contacts)
        {
            if (Contacts == null)
            {
                return BadRequest("Contacts data is null.");
            }

            string query = "UPDATE importantContact SET name = @name, work = @work, " +
                " mobilenumber = @mobilenumber, emailid = @emailid WHERE id = @ID";
            var parameters = new Dictionary<string, object>
    {
        { "@name", Contacts.Name },
        { "@work", Contacts.Work },
        { "@mobilenumber", Contacts.MobileNumber },
        { "@emailid", Contacts.EmailId },
        
        { "@ID", id }
    };


            bool success = await _help.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Student updated successfully.");
            }
            else
            {
                return NotFound("Student not found.");
            }
        }

    }
}
