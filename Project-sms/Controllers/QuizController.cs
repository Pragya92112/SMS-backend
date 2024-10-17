using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly QuizSDBh _quizSDBh;

        public QuizController(QuizSDBh quizSDBh)
        {
            _quizSDBh = quizSDBh;
        }

        [HttpGet("{SubjectId}")]
        public IActionResult GetSubjects(int SubjectId)
        {
            var subject = _quizSDBh.GetQuizSByID(SubjectId);
            return Ok(subject);
        }

        [HttpPost("Add Quiz")]
        public IActionResult AddQuiz([FromBody] CreateQuizS quiz)
        {
            _quizSDBh.AddQuizS(quiz);
            return Ok(new { Message = "Quiz added successfully" });
        }

        [HttpDelete("{QuizID}")]
        public IActionResult DeleteCourseTopics(int SubjectId)
        {
            _quizSDBh.DeleteQuizSById(SubjectId);
            return Ok(new { Message = "QuizS row deleted successfully" });
        }

        [HttpGet("row/{QuizID}")]
        public IActionResult GetQuizSRow(int SubjectId)
        {
            var timetableRow = _quizSDBh.GetQuizSRowById(SubjectId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "QuizS row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{QuizID}")]
        public IActionResult UpdateQuizS(int SubjectId, [FromBody] CreateQuizS quiz)
        {
            if (quiz.SubjectId != SubjectId)
            {
                return BadRequest(new { Message = "QuizS ID mismatch" });
            }

            _quizSDBh.UpdateQuizS(quiz);
            return Ok(new { Message = "QuizS row updated successfully" });
        }
    }
}
