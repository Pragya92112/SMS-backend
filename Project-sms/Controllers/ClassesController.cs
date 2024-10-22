using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly ClassesDBH _classesDBH;

        public ClassesController(ClassesDBH classesDBH)
        {
            _classesDBH = classesDBH;
        }

        [HttpGet("Classes")]
        public IActionResult GetStates()
        {
            var states = _classesDBH.GetAllClasses();
            return Ok(states);
        }

        [HttpPost("Add Classes")]
        public IActionResult AddState([FromBody] CreateClasses classes)
        {
            _classesDBH.AddClasses(classes);
            return Ok(new { Message = "Class added successfully" });
        }


        [HttpDelete("DeleteClass/{ClassId}")]
        public IActionResult DeleteClasses(int ClassId)
        {
            _classesDBH.DeleteClassesById(ClassId);
            return Ok(new { Message = "Classes row deleted successfully" });
        }

        [HttpGet("GetClassByID/{ClassId}")]
        public IActionResult GetClassesRow(int ClassId)
        {
            var timetableRow = _classesDBH.GetClassesRowById(ClassId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "Classes row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("UpdateClass/{ClassId}")]
        public IActionResult UpdateClasses(int ClassId, [FromBody] CreateClasses classes)
        {
            if (classes.ClassId != ClassId)
            {
                return BadRequest(new { Message = "Classes ID mismatch" });
            }

            _classesDBH.UpdateClasses(classes);
            return Ok(new { Message = "Classes row updated successfully" });
        }
    }
}
