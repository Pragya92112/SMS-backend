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
    }
}
