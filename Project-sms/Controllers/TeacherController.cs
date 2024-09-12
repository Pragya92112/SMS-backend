using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherDBH _teacherDBH;

        public TeacherController(TeacherDBH teacherDBH)
        {
            _teacherDBH = teacherDBH;
        }

        [HttpGet("GetTeacher")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT * FROM Teachers";
            var teachers = await _teacherDBH.GetDataAsync(query);
            return Ok(teachers);
        }



        [HttpPost("CreateTeacher")]
        public async Task<IActionResult> AddTeacher([FromBody] CreateTeacher teacher)
        {
            if (teacher == null)
            {
                return BadRequest("Teachers data is null.");
            }

            string query = "INSERT INTO Teachers (Name, Age, Email, Mobile, FathersName) " +
                           "VALUES (@Name, @Age,@Email,@Mobile,@FathersName)";

            var parameters = new Dictionary<string, object>
        {
            { "@Name", teacher.Name },
            { "@Age", teacher.Age },
            { "@Email", teacher.Email },
            { "@Mobile", teacher.Mobile },
            { "@FathersName", teacher.FatherName}
        };

            bool success = await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Teacher added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the Student.");
            }
        }




        [HttpDelete("DeleteTeacher/{id}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            string query = "DELETE FROM Teachers WHERE EnrollmentNo = @TeacherId";
            var parameters = new Dictionary<string, object>
        {
            { "@TeacherId", id }
        };

            bool success = await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("Teacher deleted successfully.");
            }
            else
            {
                return NotFound("Teacher not found.");
            }

        }





        [HttpGet("GetTeacher/{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            string query = "SELECT * FROM Teachers WHERE EnrollmentNo = @TeacherId";
            var parameters = new Dictionary<string, object>
    {
        { "@TeacherId", id }
    };

            var teacher = await _teacherDBH.GetDataByIdAsync(query, parameters);

            if (teacher != null)
            {
                return Ok(teacher);
            }
            else
            {
                return NotFound("Teacher not found.");
            }
        }


        [HttpPut("EditTeacher/{id}")]
        public async Task<IActionResult> EditTecaher(int id, [FromBody] CreateTeacher Teacher)
        {
            if (Teacher == null)
            {
                return BadRequest("Student data is null.");
            }

            string query = "UPDATE Teachers SET Name = @Name, Age = @Age,Email = @Email, Mobile = @Mobile, FathersName = @FathersName WHERE EnrollmentNo = @TeacherId";
            var parameters = new Dictionary<string, object>
    {
        { "@Name", Teacher.Name },
        { "@Age", Teacher.Age },
        { "@Email", Teacher.Email },
        { "@Mobile", Teacher.Mobile },
        { "@FathersName", Teacher.FatherName},
        { "@TeacherId", id }
    };


            bool success = await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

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

