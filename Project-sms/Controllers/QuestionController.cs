using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly QuestionDBH _questionDBH;

        public QuestionController(QuestionDBH questionDBH)
        {
            _questionDBH = questionDBH;
        }

        [HttpGet("{SectionId}")]
        public IActionResult GetQuestions(int QuizID)
        {
            var subject = _questionDBH.GetQuestionByID(QuizID);
            return Ok(subject);
        }

        [HttpPost("Add Question")]
        public IActionResult AddQuestion([FromBody] CreateQuestion question)
        {
            _questionDBH.AddQuestion(question);
            return Ok(new { Message = "Question added successfully" });
        }
    }


}

