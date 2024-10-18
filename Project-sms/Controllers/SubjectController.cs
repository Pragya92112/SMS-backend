using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly SubjectDBH _subjectDBH;

        public SubjectController(SubjectDBH subjectDBH)
        {
            _subjectDBH = subjectDBH;
        }

        [HttpGet("{SectionId}")]
        public IActionResult GetSubjects(int SectionId)
        {
            var subject = _subjectDBH.GetSubjectByID(SectionId);
            return Ok(subject);
        }

        [HttpPost("Add Subjects")]
        public IActionResult AddSubjects([FromBody] CreateSubject subject)
        {
            _subjectDBH.AddSubject(subject);
            return Ok(new { Message = "Subject added successfully" });
        }

        [HttpDelete("{SubjectId}")]
        public IActionResult DeleteSubject(int SubjectId)
        {
            _subjectDBH.DeleteSubjectById(SubjectId);
            return Ok(new { Message = "Subject row deleted successfully" });
        }

        [HttpGet("row/{SubjectId}")]
        public IActionResult GetSubjectRow(int SubjectId)
        {
            var timetableRow = _subjectDBH.GetSubjectRowById(SubjectId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "Subject row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{SubjectId}")]
        public IActionResult UpdateSubject(int SubjectId, [FromBody] CreateSubject subject)
        {
            if (subject.SubjectId != SubjectId)
            {
                return BadRequest(new { Message = "Subject ID mismatch" });
            }

            _subjectDBH.UpdateSubject(subject);
            return Ok(new { Message = "Subject row updated successfully" });
        }








    }
}

