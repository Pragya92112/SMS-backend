using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentTimeTableController : ControllerBase
    {
        private readonly TimeTableDBH _timeTableDBH;

        public StudentTimeTableController(TimeTableDBH timeTableDBH)
        {
            _timeTableDBH = timeTableDBH;
        }

        [HttpGet("{SectionId}")]
        public IActionResult GetTimeTable(int SectionId)
        {
            var subject = _timeTableDBH.GetTimeTableById(SectionId);
            return Ok(subject);
        }

        [HttpPost("Add TimeTable")]
        public IActionResult AddTimeTable([FromBody] TimeTable timeTable)
        {
            _timeTableDBH.AddTimeTable(timeTable);
            return Ok(new { Message = "TimeTable added successfully" });
        }
    }
}

