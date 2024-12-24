using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class ClassTeacherAssignmentController : ControllerBase
    {

        private readonly ClassTeacherAssignmentDBH _classTeacherAssignmentDBH;

        public ClassTeacherAssignmentController(ClassTeacherAssignmentDBH classTeacherAssignmentDBH)
        {
            _classTeacherAssignmentDBH = classTeacherAssignmentDBH;
        }



        [HttpPost("AddClassTeacherAssignment")]
        public IActionResult AddClassTeacherAssignment([FromBody] Create_ClassTeacherAssignment _ClassTeacherAssignment)
        {
            if (_ClassTeacherAssignment == null)
            {
                return BadRequest("ClassTeacherAssignment data is null.");
            }

            string query = "INSERT INTO ClassTeacherAssignment (AssignmentID, ClassId, SectionId, TeacherId) " +
                           "VALUES (@AssignmentID, @ClassId, @SectionId, @TeacherId)";

            var parameters = new Dictionary<string, object>
        {
            { "@AssignmentID", _ClassTeacherAssignment.AssignmentID },
            { "@ClassId", _ClassTeacherAssignment.ClassId },
            { "@SectionId", _ClassTeacherAssignment.SectionId },
            { "@TeacherId", _ClassTeacherAssignment.TeacherId }
        };

            bool success = await _classTeacherAssignmentDBH.ExecuteNonQueryAsync(query, parameters);

            if (success)
            {
                return Ok("ClassTeacherAssignment added successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while adding the ClassTeacherAssignment.");
            }
        }
    }
}
