using Microsoft.AspNetCore.Authorization;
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
        [Authorize(Roles ="Student,Admin")]
        public IActionResult GetTimeTable(int SectionId)
        {
            var subject = _timeTableDBH.GetTimeTableById(SectionId);
            return Ok(subject);
        }

        [HttpPost("AddTimeTable")]
        public IActionResult AddTimeTable([FromBody] TimeTableRequest request)
        {
            if (request.TimeTableEntries == null || request.TimeTableEntries.Count == 0)
            {
                return BadRequest(new { Message = "No timetable entries provided." });
            }

            _timeTableDBH.AddTimeTableEntries(request);
            return Ok(new { Message = "Timetable entries added successfully." });
        }

        [HttpDelete("{TimetbaleId}")]
        public IActionResult DeleteTimeTable(int TimetbaleId)
        {
            _timeTableDBH.DeleteTimeTableById(TimetbaleId);
            return Ok(new { Message = "TimeTable row deleted successfully" });
        }


        [HttpGet("row/{TimetbaleId}")]
        public IActionResult GetTimeTableRow(int TimetbaleId)
        {
            var timetableRow = _timeTableDBH.GetTimeTableRowById(TimetbaleId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "TimeTable row not found" });
            }
            return Ok(timetableRow);
        }

        [HttpPut("{TimetbaleId}")]
        public IActionResult UpdateTimeTable(int TimetbaleId, [FromBody] TimeTable timeTable)
        {
            if (timeTable.TimetbaleId != TimetbaleId)
            {
                return BadRequest(new { Message = "Timetable ID mismatch" });
            }

            _timeTableDBH.UpdateTimeTable(timeTable);
            return Ok(new { Message = "TimeTable row updated successfully" });
        }

    }
}

