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
            var subject = _quizSDBh.GetQuizByID(SubjectId);
            return Ok(subject);
        }

        [HttpPost("Add Quiz")]
        public IActionResult AddQuiz([FromBody] CreateQuizS quiz)
        {
            _quizSDBh.AddQuiz(quiz);
            return Ok(new { Message = "Quiz added successfully" });
        }
    }
}
