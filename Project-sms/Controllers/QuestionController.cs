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

        [HttpGet("{QuizID}")]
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


        [HttpDelete("{QuestionID}")]
        public IActionResult DeleteQuestion(int QuestionID)
        {
            _questionDBH.DeleteQuestionById(QuestionID);
            return Ok(new { Message = "Question row deleted successfully" });
        }

        [HttpGet("row/{QuestionID}")]
        public IActionResult GetQuestionRow(int QuestionID)
        {
            var timetableRow = _questionDBH.GetQuestionRowById(QuestionID);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "Question row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{QuestionID}")]
        public IActionResult UpdateQuestion(int QuestionID, [FromBody] CreateQuestion question)
        {
            if (question.QuestionID != QuestionID)
            {
                return BadRequest(new { Message = "Question ID mismatch" });
            }

            _questionDBH.UpdateQuestion(question);
            return Ok(new { Message = "Question row updated successfully" });
        }





    }


}

