using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class DoubtStudentController : ControllerBase
    {
        private readonly DoubtStudentDBH _doubtStudentDBH;

        public DoubtStudentController(DoubtStudentDBH doubtStudentDBH)
        {
            _doubtStudentDBH = doubtStudentDBH;
        }

        [HttpGet("GetByEnrollmentNumber/{EnrollmentNumber}")]
        public IActionResult GetStudentDoubts(int EnrollmentNumber)
        {
            var doubts = _doubtStudentDBH.GetDoubtStudentByID(EnrollmentNumber);
            return Ok(doubts);
        }

        [HttpPost("Add StudentDoubts")]
        public IActionResult AddStudentDoubts  ([FromBody] DoubtStudent student)
        {
            _doubtStudentDBH.AddStudentDoubts(student);
            return Ok(new { Message = "StudentDoubts added successfully" });
        }


        [HttpDelete("DeleteStudentDoubtsByID/{DoubtId}")]
        public IActionResult DeleteStudentDoubts(int DoubtId)
        {
            _doubtStudentDBH.DeleteStudentDoubtsById(DoubtId);
            return Ok(new { Message = "StudentDoubts row deleted successfully" });
        }

        [HttpGet("GetByDoubtID/{DoubtId}")]
        public IActionResult GetTimeTableRow(int DoubtId)
        {
            var doubts = _doubtStudentDBH.GetStudentDoubtsRowById(DoubtId);
            if (doubts == null)
            {
                return NotFound(new { Message = "StudentDoubts row not found" });
            }
            return Ok(doubts);
        }


        [HttpPut("UpdateByDoubtId/{DoubtId}")]
        public IActionResult UpdateStudentDoubts(int DoubtId, [FromBody] DoubtStudent student)
        {
            if (student.DoubtId != DoubtId)
            {
                return BadRequest(new { Message = "StudentDoubts ID mismatch" });
            }

            _doubtStudentDBH.UpdateStudentDoubts(student);
            return Ok(new { Message = "StudentDoubts row updated successfully" });
        }
    }
}
