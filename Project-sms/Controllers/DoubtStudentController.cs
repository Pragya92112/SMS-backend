using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoubtStudentController : ControllerBase
    {
        private readonly DoubtStudentDBH _doubtStudent;

        public DoubtStudentController(DoubtStudentDBH doubtStudent)
        {
            _doubtStudent = doubtStudent;
        }

        [HttpGet("GetDoubtStudents")]
        public async Task<IActionResult> GetEmployees()
        {
            string query = "SELECT * FROM Doubts";
            var Doubts = await _doubtStudent.GetDataAsync(query);
            return Ok(Doubts);
        }


        [HttpPost("CreateDoubtStudents")]
        public async Task<IActionResult> AddDoubtStudents([FromBody] DoubtStudent student)
        {
            if (student == null)
            {
                return BadRequest("DoubtStudents data is null.");
            }

            string query = "INSERT INTO Doubts (DoubtText) " +
                           "VALUES (@DoubtText)";

            var parameters = new Dictionary<string, object>
        {
            { "@DoubtText", student.DoubtText },
        };

            bool success = await _doubtStudent.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("StudentDoubt added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the StudentDoubt.");
            }
        }


        [HttpDelete("DeleteDoubtStudents/{id}")]
        public async Task<IActionResult> DeleteDoubtStudent(int id)
        {
            string query = "DELETE FROM Doubts WHERE DoubtId = @DoubtId";
            var parameters = new Dictionary<string, object>
        {
            { "@DoubtId", id }
        };

            bool success = await _doubtStudent.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("StudentDoubt deleted successfully.");
            }
            else
            {
                return NotFound("StudentDoubt not found.");
            }

        }



        [HttpGet("GetDoubtStudente/{id}")]
        public async Task<IActionResult> GetDoubtStudentById(int id)
        {
            string query = "SELECT * FROM Doubts WHERE DoubtId = @DoubtId";
            var parameters = new Dictionary<string, object>
    {
        { "@DoubtId", id }
    };

            var student = await _doubtStudent.GetDataByIdAsync(query, parameters);

            if (student != null)
            {
                return Ok(student);
            }
            else
            {
                return NotFound("StudentDoubt not found.");
            }
        }


        [HttpPut("EditDoubtStudent/{id}")]
        public async Task<IActionResult> EditDoubtStudent(int id, [FromBody] DoubtStudent Student)
        {
            if (Student == null)
            {
                return BadRequest("StudentDoubt data is null.");
            }

            string query = "UPDATE Doubts SET DoubtText = @DoubtText" +
                " WHERE DoubtId = @DoubtId";
            var parameters = new Dictionary<string, object>
    {
        { "@DoubtText", Student.DoubtText },
    };


            bool success = await _doubtStudent.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("StudentDoubt updated successfully.");
            }
            else
            {
                return NotFound("StudentDoubt not found.");
            }
        }
    }
}
