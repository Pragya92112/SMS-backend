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

    //[HttpGet("GetCreate_ClassTeacherAssignment/{ClassId,SectionId,TeacherId}")]
    //public IActionResult GetCreate_ClassTeacherAssignmentByID(int ClassId, int SectionId, int TeacherId)
    //{
    //    var assignments = _classTeacherAssignmentDBH.GetCreate_ClassTeacherAssignmentByID(ClassId, SectionId, TeacherId);
    //    return Ok(assignments);
    //}



    //[HttpDelete("DeleteCreate_ClassTeacherAssignment/{AssignmentID}")]
    //public IActionResult DeleteCreate_ClassTeacherAssignmentById(int AssignmentID)
    //{
    //    _classTeacherAssignmentDBH.DeleteCreate_ClassTeacherAssignmentById(AssignmentID);
    //    return Ok(new { Message = "Create_ClassTeacherAssignment row deleted successfully" });
    //}


    //[HttpGet("GetCreate_ClassTeacherAssignmentByID/{AssignmentID}")]
    //public IActionResult GetCreate_ClassTeacherAssignmentById(int AssignmentID)
    //{
    //    var assignments = _classTeacherAssignmentDBH.GetCreate_ClassTeacherAssignmentById(AssignmentID);
    //    if (assignments == null)
    //    {
    //        return NotFound(new { Message = "Create_ClassTeacherAssignment row not found" });
    //    }
    //    return Ok(assignments);
    //}


}