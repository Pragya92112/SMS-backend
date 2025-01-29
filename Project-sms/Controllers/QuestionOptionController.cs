using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class QuestionOptionController : ControllerBase
    {
        private readonly QuestionOptionDBH _dbh;

        public QuestionOptionController(QuestionOptionDBH dbh)
        {
            _dbh = dbh;
        }

        
        [HttpPost("AddQuestionsWithOptions")]
        public IActionResult AddQuestionsWithOptions([FromBody] AddQuestionsRequest request)
        {
            if (request == null || request.QuizId <= 0 || request.Questions == null || !request.Questions.Any())
            {
                return BadRequest("Invalid request payload.");
            }

            try
            {
                _dbh.AddQuestionsWithOptions(request.QuizId, request.Questions);
                return Ok(new {Mesaage= "Questions and options added successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetQuestionsByQuizId/{quizId}")]
        public IActionResult GetQuestionsByQuizId(int quizId)
        {
            try
            {
                var questions = _dbh.GetQuestionsByQuizId(quizId);
                if (questions == null || !questions.Any())
                {
                    return NotFound($"No questions found for Quiz ID: {quizId}");
                }
                return Ok(questions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

    }
}
