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
            string result = _classTeacherAssignmentDBH.AddClassTeacherAssignment(_ClassTeacherAssignment);

            if (result.Contains("already assigned"))
            {
                return BadRequest(new { Message = result });
            }

            return Ok(new { Message = result });
        }
    }

}