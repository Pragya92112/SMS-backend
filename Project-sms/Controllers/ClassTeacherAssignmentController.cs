using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Collections.Generic;
using static System.Collections.Specialized.BitVector32;
using System.Xml.Linq;

namespace Project_sms.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClassTeacherAssignmentController : ControllerBase
    {
        private readonly ClassTeacherAssignmentDBH _classTeacherAssignmentDBH;

        public ClassTeacherAssignmentController(ClassTeacherAssignmentDBH classTeacherAssignmentDBH)
        {
            _classTeacherAssignmentDBH = classTeacherAssignmentDBH;
        }

        [HttpPost("Add")]
        public IActionResult AddClassTeacherAssignment([FromBody] Create_ClassTeacherAssignment _ClassTeacherAssignment)
        {
            string result = _classTeacherAssignmentDBH.AddClassTeacherAssignment(_ClassTeacherAssignment);

            if (result.Contains("already assigned"))
            {
                return BadRequest(new { Message = result });
            }

            return Ok(new { Message = result });
        }

        [HttpPut("Update/{id}")]
        public IActionResult UpdateClassTeacherAssignment(int id, [FromBody] Create_ClassTeacherAssignment _ClassTeacherAssignment)
        {
            string result = _classTeacherAssignmentDBH.UpdateClassTeacherAssignment(id, _ClassTeacherAssignment);

            if (result.Contains("does not exist"))
            {
                return BadRequest(new { Message = result });
            }

            if (result.Contains("already assigned"))
            {
                return BadRequest(new { Message = result });
            }

            if (result.Contains("not found"))
            {
                return NotFound(new { Message = result });
            }

            return Ok(new { Message = result });
        }


        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteClassTeacherAssignment(int id)
        {
            string result = _classTeacherAssignmentDBH.DeleteClassTeacherAssignment(id);
            return Ok(new { Message = result });
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetClassTeacherAssignmentById(int id)
        {
            var assignment = _classTeacherAssignmentDBH.GetClassTeacherAssignmentById(id);

            if (assignment == null)
            {
                return NotFound(new { Message = "Assignment not found." });
            }

            return Ok(assignment);
        }

       

        [HttpGet("GetALLClassTeachers")]
        public async Task<IActionResult> GetEmployees()
        {
            string query = "SELECT \r\n  a.AssignmentID,  c.ClassName, \r\n s.SectionName, \r\n t.Name, \r\n a.ClassId, \r\n a.SectionId, \r\n a.TeacherId\r\nFROM \r\n ClassTeacherAssignment a\r\nJOIN \r\n Classes c ON a.ClassId = c.ClassId\r\nJOIN \r\n Sections s ON a.SectionId = s.SectionId\r\nJOIN \r\n AddTeachers t ON a.TeacherId = t.EnrollmentNumber\r\n";
            var employees = await _classTeacherAssignmentDBH.GetDataAsync(query);
            return Ok(employees);
        }
    }
}
