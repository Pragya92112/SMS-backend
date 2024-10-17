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
        public IActionResult DeleteSubject(int SectionId)
        {
            _subjectDBH.DeleteSubjectById(SectionId);
            return Ok(new { Message = "Subject row deleted successfully" });
        }

        [HttpGet("row/{SubjectId}")]
        public IActionResult GetSubjectRow(int SectionId)
        {
            var timetableRow = _subjectDBH.GetSubjectRowById(SectionId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "Subject row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{SubjectId}")]
        public IActionResult UpdateSubject(int SectionId, [FromBody] CreateSubject subject)
        {
            if (subject.SectionId != SectionId)
            {
                return BadRequest(new { Message = "Subject ID mismatch" });
            }

            _subjectDBH.UpdateSubject(subject);
            return Ok(new { Message = "Subject row updated successfully" });
        }








    }
}

