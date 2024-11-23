using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    public class TeacherDoubtController : ControllerBase
    {
        private readonly TeacherDoubtDBH _teacherDoubtDBH;

        public TeacherDoubtController(TeacherDoubtDBH teacherDoubtDBH)
        {
            _teacherDoubtDBH = teacherDoubtDBH;
        }

        [HttpGet("GetDoubtsByEnrollmentNumbers/{EnrollmentNumber}")]
        public IActionResult GetTeacherDoubts(int EnrollmentNumber)
        {
            var doubts = _teacherDoubtDBH.GetDoubtTeacherByID(EnrollmentNumber);
            return Ok(doubts);
        }

        [HttpPost("Add TeacherDoubts")]
        public IActionResult AddTeacherDoubts ([FromBody] CreateTeacherDoubt teacherDoubt)
        {
            _teacherDoubtDBH.AddTeacherDoubts(teacherDoubt);
            return Ok(new { Message = "TeacherDoubts added successfully" });
        }


        [HttpDelete("DeleteTeacherDoubtsByID/{DoubtId}")]
        public IActionResult DeleteStudentDoubts(int DoubtId)
        {
            _teacherDoubtDBH.DeleteTeacherDoubtsById(DoubtId);
            return Ok(new { Message = "TeacherDoubts row deleted successfully" });
        }

        [HttpGet("GetDoubtByID/{DoubtId}")]
        public IActionResult GetTimeTableRow(int DoubtId)
        {
            var doubts = _teacherDoubtDBH.GetTeacherDoubtsRowById(DoubtId);
            if (doubts == null)
            {
                return NotFound(new { Message = "TeacherDoubts row not found" });
            }
            return Ok(doubts);
        }


        [HttpPut("UpdateDoubtById/{DoubtId}")]
        public IActionResult UpdateTeacherDoubts (int DoubtId, [FromBody] CreateTeacherDoubt teacherDoubt)
        {
            if (teacherDoubt.DoubtId != DoubtId)
            {
                return BadRequest(new { Message = "TeacherDoubts ID mismatch" });
            }

            _teacherDoubtDBH.UpdateTeacherDoubts(teacherDoubt);
            return Ok(new { Message = "TeacherDoubts row updated successfully" });
        }

    }
}
