using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionOptionController : ControllerBase
    {
        private readonly QuestionOptionDBH _questionOptionDBH;

        public QuestionOptionController(QuestionOptionDBH questionOptionDBH)
        {
            _questionOptionDBH = questionOptionDBH;
        }

        [HttpGet("{QuestionID}")]
        public IActionResult GetQuestionOptions(int QuestionID)
        {
            var subject = _questionOptionDBH.GetQuestionOptionByID(QuestionID);
            return Ok(subject);
        }

        [HttpPost("Add QuestionOptions")]
        public IActionResult AddQuestionOption([FromBody] CreateQuestionOption questionoption)
        {
            _questionOptionDBH.AddQuestionOption(questionoption);
            return Ok(new { Message = "QuestionOption added successfully" });
        }

        [HttpDelete("{OptionID}")]
        public IActionResult DeleteQuestionOption(int QuestionID)
        {
            _questionOptionDBH.DeleteQuestionOptionById(QuestionID);
            return Ok(new { Message = "QuestionOption row deleted successfully" });
        }

        [HttpGet("row/{OptionID}")]
        public IActionResult GetQuestionOptionRow(int QuestionID)
        {
            var timetableRow = _questionOptionDBH.GetQuestionOptionRowById(QuestionID);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "QuestionOption row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{OptionID}")]
        public IActionResult UpdateQuestion(int QuestionID, [FromBody] CreateQuestionOption questionoption)
        {
            if (questionoption.QuestionID != QuestionID)
            {
                return BadRequest(new { Message = "QuestionOption ID mismatch" });
            }

            _questionOptionDBH.UpdateQuestionOption(questionoption);
            return Ok(new { Message = "QuestionOption row updated successfully" });
        }
    }
}

