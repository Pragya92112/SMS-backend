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
    }
}

