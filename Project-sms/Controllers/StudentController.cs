using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly DatabaseHelper _databaseHelper;

        public StudentController(DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        [HttpGet("GetStudents")]
        public async Task<IActionResult> GetEmployees()
        {
            string query = "SELECT * FROM Students";
            var employees = await _databaseHelper.GetDataAsync(query);
            return Ok(employees);
        }



        [HttpPost("CreateStudents")]
        public async Task<IActionResult> AddStudent([FromBody] CreateStudent student)
        {
            if (student == null)
            {
                return BadRequest("Students data is null.");
            }

            string query = "INSERT INTO Students (Name, Age, Class, Section, Email, Mobile, FathersName) " +
                           "VALUES (@Name, @Age, @Class, @Section,@Email,@Mobile,@FathersName)";

            var parameters = new Dictionary<string, object>
        {
            { "@Name", student.Name },
            { "@Age", student.Age },
            { "@Class", student.Class },
            { "@Section", student.Section },
            { "@Email", student.Email },
            { "@Mobile", student.Mobile },
            { "@FathersName", student.FatherName}
        };

            bool success = await _databaseHelper.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Student added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the Student.");
            }
        }




        [HttpDelete("DeleteStudents/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            string query = "DELETE FROM Students WHERE EnrollmentNo = @StudentId";
            var parameters = new Dictionary<string, object>
        {
            { "@StudentId", id }
        };

            bool success = await _databaseHelper.ExecuteNonQueryAsync(query, parameters);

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
