using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizSubjectController : ControllerBase
    {
        private readonly QuizDBH _quizDBH;

        public QuizSubjectController(QuizDBH quizDBH)
        {
            _quizDBH = quizDBH;
        }

        [HttpGet("{SectionId}")]
        public IActionResult GetSubjects(int SectionId)
        {
            var subject = _quizDBH.GetQuizByID(SectionId);
            return Ok(subject);
        }

        [HttpPost("Add Quiz")]
        public IActionResult AddQuiz([FromBody] CreateQuiz quiz)
        {
            _quizDBH.AddQuiz(quiz);
            return Ok(new { Message = "Quiz added successfully" });
        }

        [HttpDelete("{SubjectId}")]
        public IActionResult DeleteQuizSubject(int SectionId)
        {
            _quizDBH.DeleteQuizSubjectById(SectionId);
            return Ok(new { Message = "QuizSubject row deleted successfully" });
        }

        [HttpGet("row/{SubjectId}")]
        public IActionResult GetQuizSubjectRow(int SectionId)
        {
            var timetableRow = _quizDBH.GetQuizRowById(SectionId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "QuizSubject row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{SubjectId}")]
        public IActionResult UpdateQuizSubject(int SectionId, [FromBody] CreateQuiz quiz)
        {
            if (quiz.SectionId != SectionId)
            {
                return BadRequest(new { Message = "QuizSubject ID mismatch" });
            }

            _quizDBH.UpdateQuiz(quiz);
            return Ok(new { Message = "QuizSubject row updated successfully" });
        }
    }
}
