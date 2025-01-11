using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class StudentTimeTableDetailsController : ControllerBase
    {

        private readonly StudentTimeTableDetailsDBH _studentTimeTableDetailsDBH;

        public StudentTimeTableDetailsController(StudentTimeTableDetailsDBH studentTimeTableDetailsDBH)
        {
            _studentTimeTableDetailsDBH = studentTimeTableDetailsDBH;
        }

        [HttpGet("TimeTablesDetails/{SectionId}")]
        public IActionResult GetTimeTableDetails(int SectionId)
        {
            var details = _studentTimeTableDetailsDBH.GetTimeTableDetailsBySectionId(SectionId);
            return Ok(details);
        }


        [HttpGet("RowTimeTablesDetails/{TimetbaleId}")]
        public IActionResult GetTimeTableDetailsRowById(int TimetbaleId)
        {
            var timetableRow = _studentTimeTableDetailsDBH.GetTimeTableDetailsRowById(TimetbaleId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "TimeTableDetails row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPost("AddTimeTableDetails")]
        public IActionResult AddTimeTable([FromBody] StudentTimeTableDetailsRequest request)
        {
            if (request.TimeTableDetailsList == null || request.TimeTableDetailsList.Count == 0)
            {
                return BadRequest(new { Message = "TimeTableDetails list cannot be empty." });
            }

            _studentTimeTableDetailsDBH.AddTimeTableDetails(request.TimeTableDetailsList, request.SectionId);
            return Ok(new { Message = "TimeTableDetails added successfully." });
        }


        [HttpDelete("DeleteTimeTableDetails/{TimetbaleId}")]
        public IActionResult DeleteTimeTableDetails(int TimetbaleId)
        {
            _studentTimeTableDetailsDBH.DeleteTimeTableDetailsById(TimetbaleId);
            return Ok(new { Message = "TimeTableDetails row deleted successfully" });
        }



        [HttpPut("UpdateTimeTableDetails{TimetbaleId}")]
        public IActionResult UpdateTimeTable(int TimetbaleId, [FromBody] CreateStudentTimeTableDetails timeTable)
        {
            if (timeTable.TimetableDetailsId != TimetbaleId)
            {
                return BadRequest(new { Message = "Timetable ID mismatch" });
            }

            _studentTimeTableDetailsDBH.UpdateTimeTableDetails(timeTable);
            return Ok(new { Message = "TimeTable row updated successfully" });
        }

    }
}
