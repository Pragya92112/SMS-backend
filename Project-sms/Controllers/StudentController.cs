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
            string query = "SELECT \r\n    c.ClassName, \r\n    s.SectionName, \r\n    t.Name, \r\n    a.ClassId, \r\n    a.SectionId, \r\n    a.TeacherId\r\nFROM \r\n    ClassTeacherAssignment a\r\nJOIN \r\n    Classes c ON a.ClassId = c.ClassId\r\nJOIN \r\n    Sections s ON a.SectionId = s.SectionId\r\nJOIN \r\n    AddTeachers t ON a.TeacherId = t.EnrollmentNumber\r\n";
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





        [HttpGet("GetStudente/{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            string query = "SELECT * FROM Students WHERE EnrollmentNo = @StudentId";
            var parameters = new Dictionary<string, object>
    {
        { "@StudentId", id }
    };

            var student = await _databaseHelper.GetDataByIdAsync(query, parameters);

            if (student != null)
            {
                return Ok(student);
            }
            else
            {
                return NotFound("Student not found.");
            }
        }


        [HttpPut("EditStudent/{id}")]
        public async Task<IActionResult> EditStudent(int id, [FromBody] CreateStudent Student)
        {
            if (Student == null)
            {
                return BadRequest("Student data is null.");
            }

            string query = "UPDATE Students SET Name = @Name, Age = @Age, Class = @Class," +
                " Section = @Section, Email = @Email, Mobile = @Mobile, FathersName = @FathersName WHERE EnrollmentNo = @StudentId";
            var parameters = new Dictionary<string, object>
    {
        { "@Name", Student.Name },
        { "@Age", Student.Age },
        { "@Class", Student.Class },
        { "@Section", Student.Section },
        { "@Email", Student.Email },
        { "@Mobile", Student.Mobile },
        { "@FathersName", Student.FatherName},
        { "@StudentId", id }
    };


            bool success = await _databaseHelper.ExecuteNonQueryAsync(query, parameters);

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
