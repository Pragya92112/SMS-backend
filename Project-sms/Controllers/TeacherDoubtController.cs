using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherDoubtController : ControllerBase
    {
        private readonly TeacherDoubtDBH _teacherDBH;

        public TeacherDoubtController(TeacherDoubtDBH teacherDBH)
        {
            _teacherDBH = teacherDBH;
        }

        [HttpGet("GetTeacherDoubts")]
        public async Task<IActionResult> GetEmployees()
        {
            string query = "SELECT * FROM TeacherDoubts";
            var Doubts = await _teacherDBH.GetDataAsync(query);
            return Ok(Doubts);
        }


        [HttpPost("CreateTeacherDoubts")]
        public async Task<IActionResult> AddTeacherDoubts([FromBody] CreateTeacherDoubt teacherDoubt)
        {
            if (teacherDoubt == null)
            {
                return BadRequest("DoubtTeacher data is null.");
            }

            string query = "INSERT INTO TeacherDoubts (DoubtText) " +
                           "VALUES (@DoubtText)";

            var parameters = new Dictionary<string, object>
        {
            { "@DoubtText", teacherDoubt.DoubtText },
            };

            bool success = await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("TeacherDoubt added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the TeacherDoubt.");
            }
        }

        [HttpDelete("DeleteTeacherDoubts/{id}")]
        public async Task<IActionResult> DeleteTeacherDoubts(int id)
        {
            string query = "DELETE FROM TeacherDoubts WHERE DoubtId = @DoubtId";
            var parameters = new Dictionary<string, object>
        {
            { "@DoubtId", id }
        };

            bool success = await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("TeacherDoubt deleted successfully.");
            }
            else
            {
                return NotFound("TeacherDoubt not found.");
            }

        }


        [HttpGet("GetTeacherDoubts/{id}")]
        public async Task<IActionResult> GetTeacherDoubtsById(int id)
        {
            string query = "SELECT * FROM TeacherDoubts WHERE DoubtId = @DoubtId";
            var parameters = new Dictionary<string, object>
    {
        { "@DoubtId", id }
    };

            var student = await _teacherDBH.GetDataByIdAsync(query, parameters);

            if (student != null)
            {
                return Ok(student);
            }
            else
            {
                return NotFound("TeacherDoubt not found.");
            }
        }


        [HttpPut("EditTeacherDoubts/{id}")]
        public async Task<IActionResult> EditTeacherDoubts(int id, [FromBody] CreateTeacherDoubt teacherDoubt)
        {
            if (teacherDoubt == null)
            {
                return BadRequest("StudentDoubt data is null.");
            }

            string query = "UPDATE TeacherDoubts SET DoubtText = @DoubtText WHERE DoubtId = @DoubtId";
            var parameters = new Dictionary<string, object>
    {
        { "@DoubtText", teacherDoubt.DoubtText },
        { "@DoubtId", id }
    };


            bool success = await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Teacher Doubt updated successfully.");
            }
            else
            {
                return NotFound("Teacher Doubt not found.");
            }
        }
    }
}
