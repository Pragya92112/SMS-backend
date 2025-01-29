using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class StudentQuizController : ControllerBase
    {
        private readonly QuizDBHelper _quizDBHelper;

        public StudentQuizController(IConfiguration configuration)
        {
            _quizDBHelper = new QuizDBHelper(configuration.GetConnectionString("DefaultConnection"));
        }

        [HttpPost("submitQuiz")]
        public IActionResult SubmitQuiz([FromBody] StudentQuizSubmission submission)
        {
            try
            {
                if (submission == null || submission.Answers == null || !submission.Answers.Any())
                {
                    return BadRequest("Invalid quiz submission data.");
                }

                bool alreadySubmitted = _quizDBHelper.HasAlreadySubmitted(submission.EnrollmentNumber, submission.QuizID);
                if (alreadySubmitted)
                {
                    return Conflict(new { Message = "You have already submitted this quiz." });
                }

                int submissionId = _quizDBHelper.SubmitQuiz(submission);
                return Ok(new { Message = "Quiz submitted successfully!", SubmissionID = submissionId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while submitting the quiz.", Error = ex.Message });
            }
        }
    }
}
