using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    public class Academic_CalenderController : ControllerBase
    {
        private readonly Academic_CalenderDBH _academic_CalenderDBH;

        public Academic_CalenderController(Academic_CalenderDBH academic_CalenderDBH)
        {
            _academic_CalenderDBH = academic_CalenderDBH;
        }

        [HttpGet("Academic_Calender/{AcademicYearID}")]
        public IActionResult GetAcademic_CalenderById(int AcademicYearID)
        {
            var calender = _academic_CalenderDBH.GetAcademic_CalenderById(AcademicYearID);
            return Ok(calender);
        }


        [HttpGet("RowAcademic_Calender/{id}")]
        public IActionResult GetAcademic_CalenderRowById(int id)
        {
            var calender = _academic_CalenderDBH.GetAcademic_CalenderRowById(id);
            if (calender == null)
            {
                return NotFound(new { Message = "Academic_Calender row not found" });
            }
            return Ok(calender);
        }

        [HttpPost("AddAcademic_Calender")]
        public IActionResult AddMultipleAcademic_Calendar([FromBody] AcademicCalendarBatchRequest request)
        {
            if (request == null || request.AcademicYearID <= 0 || request.Events == null || !request.Events.Any())
                return BadRequest(new { Message = "Invalid or empty academic calendar data." });

            _academic_CalenderDBH.AddMultipleAcademic_CalendarWithYear(request.AcademicYearID, request.Events);
            return Ok(new { Message = $"{request.Events.Count} Academic_Calendar records added successfully for Academic Year ID: {request.AcademicYearID}" });
        }




        [HttpDelete("DeleteAcademic_Calender/{id}")]
        public IActionResult DeleteAcademic_CalenderById(int id)
        {
            _academic_CalenderDBH.Deleteacademic_calendarById(id); 
            return Ok(new { Message = "Academic_Calender row deleted successfully" });
        }


        [HttpPut("UpdateAcademic_Calender{id}")]
        public IActionResult UpdateLeaveApplicationsTeacher(int id, [FromBody] Academic_Calender _Calender)
        {
            if (_Calender.id != id)
            {
                return BadRequest(new { Message = "Academic_Calender ID mismatch" });
            }

            _academic_CalenderDBH.UpdateAcademic_Calender(_Calender);
            return Ok(new { Message = "Academic_Calender row updated successfully" });
        }







    }
}
