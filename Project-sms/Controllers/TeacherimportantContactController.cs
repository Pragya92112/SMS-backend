using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherimportantContactController : ControllerBase
    {
        private readonly TeacherimportantContactDBH _teacherimportantContactDBH;

        public TeacherimportantContactController(TeacherimportantContactDBH teacherimportantContactDBH)
        {
            _teacherimportantContactDBH = teacherimportantContactDBH;
        }

        [HttpGet("GetTeacherimportantContact")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT * FROM TeacherimportantContact";
            var teachers = await _teacherimportantContactDBH.GetDataAsync(query);
            return Ok(teachers);
        }

        [HttpPost("CreateTeacherimportantContact")]
        public async Task<IActionResult> AddTeacherimportantContact([FromBody] TeacherimportantContact teacherimportantContact)
        {
            if (teacherimportantContact == null)
            {
                return BadRequest("Teacher data is null.");
            }

            string query = "INSERT INTO TeacherimportantContact (name, work, mobilenumber, emailid) " +
                           "VALUES (@name, @work, @mobilenumber, @emailid)";

            var parameters = new Dictionary<string, object>
        {
            { "@name", teacherimportantContact.Name },
            { "@work", teacherimportantContact.Work },
            { "@mobilenumber", teacherimportantContact.MobileNumber },
            { "@emailid", teacherimportantContact.EmailId }
        };

            bool success = await _teacherimportantContactDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Teacher added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the Teacher.");
            }

        }

        [HttpDelete("DeleteTeacherimportantContact/{id}")]
        public async Task<IActionResult> DeleteTeacherimportantContact(int id)
        {
            string query = "DELETE FROM TeacherimportantContact WHERE id = @Id";
            var parameters = new Dictionary<string, object>
        {
            { "@Id", id }
        };

            bool success = await _teacherimportantContactDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Teacher deleted successfully.");
            }
            else
            {
                return NotFound("Teacher not found.");
            }

        }

        [HttpGet("GetTeacherimportantContact/{id}")]
        public async Task<IActionResult> GetContactsById(int id)
        {
            string query = "SELECT * FROM TeacherimportantContact WHERE id = @Id";
            var parameters = new Dictionary<string, object>
    {
        { "@Id", id }
    };

            var contacts = await _teacherimportantContactDBH.GetDataByIdAsync(query, parameters);

            if (contacts != null)
            {
                return Ok(contacts);
            }
            else
            {
                return NotFound("teacherimportantContact not found.");
            }
        }


        [HttpPut("EditTeacherimportantContact/{id}")]
        public async Task<IActionResult> EditContacts(int id, [FromBody] TeacherimportantContact teacherimportantContact)
        {
            if (teacherimportantContact == null)
            {
                return BadRequest("teacherimportantContact data is null.");
            }

            string query = "UPDATE TeacherimportantContact SET name = @name, work = @work, " +
                " mobilenumber = @mobilenumber, emailid = @emailid WHERE id = @ID";
            var parameters = new Dictionary<string, object>
    {
        { "@name", teacherimportantContact.Name },
        { "@work", teacherimportantContact.Work },
        { "@mobilenumber", teacherimportantContact.MobileNumber },
        { "@emailid", teacherimportantContact.EmailId },

        { "@ID", id }
    };


            bool success = await _teacherimportantContactDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Teacher updated successfully.");
            }
            else
            {
                return NotFound("Teacher not found.");
            }
        }

    }
}

