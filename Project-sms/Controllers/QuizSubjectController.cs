using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Data.SqlClient;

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
        public IActionResult DeleteQuizSubject(int SubjectId)
        {
            _quizDBH.DeleteQuizSubjectById(SubjectId);
            return Ok(new { Message = "QuizSubject row deleted successfully" });
        }

        [HttpGet("row/{SubjectId}")]
        public IActionResult GetQuizSubjectRow(int SubjectId)
        {
            var timetableRow = _quizDBH.GetQuizRowById(SubjectId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "QuizSubject row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{SubjectId}")]
        public IActionResult UpdateQuizSubject(int SubjectId, [FromBody] CreateQuiz quiz)
        {
            if (quiz.SubjectId != SubjectId)
            {
                return BadRequest(new { Message = "QuizSubject ID mismatch" });
            }

            _quizDBH.UpdateQuiz(quiz);
            return Ok(new { Message = "QuizSubject row updated successfully" });
        }




        [HttpGet("GetQuizzesBySubjectId/{subjectId}")]
        public IActionResult GetQuizzesBySubjectId(int subjectId)
        {
            try
            {
                var quizzes = _quizDBH.GetQuizzesBySubjectId(subjectId);
                if (quizzes == null || !quizzes.Any())
                {
                    return NotFound($"No quizzes found for Subject ID: {subjectId}");
                }
                return Ok(quizzes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }




        
        

            [HttpGet("GetQuizDetailsWithQuestions/{quizId}")]
            public IActionResult GetQuizDetailsWithQuestions(int quizId)
            {
                try
                {
                    var quizDetails = _quizDBH.GetQuizDetailsWithQuestions(quizId);
                    if (quizDetails == null || quizDetails.Questions == null || quizDetails.Questions.Count == 0)
                    {
                        return NotFound($"Quiz with ID {quizId} not found or has no questions.");
                    }

                    return Ok(quizDetails);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"An error occurred while fetching the quiz details: {ex.Message}");
                }
            }
        }




    }



