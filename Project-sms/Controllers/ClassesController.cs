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
    }
}
