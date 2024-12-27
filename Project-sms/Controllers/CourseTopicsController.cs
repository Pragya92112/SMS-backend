using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{

    [ApiController]
    public class CourseTopicsController : ControllerBase
    {
        private readonly CourseTopicDBH _dbHelper;

        public CourseTopicsController(IConfiguration configuration)
        {
            _dbHelper = new CourseTopicDBH(configuration.GetConnectionString("DefaultConnection"));
        }

        [HttpPost("AddMultipleTopics")]
        public IActionResult AddMultipleTopics([FromBody] MultipleCourseTopicsModel model)
        {
            if (model == null || model.Topics == null || !model.Topics.Any())
            {
                return BadRequest("Invalid input data.");
            }

            foreach (var topic in model.Topics)
            {
                if (string.IsNullOrEmpty(topic.TopicName) || topic.SubjectId <= 0)
                {
                    return BadRequest("All topics must have valid TopicName and SubjectId.");
                }
            }

            if (_dbHelper.AddMultipleTopics(model.Topics, out string errorMessage))
            {
                return Ok(new { Message = "Subject Topic added successfully" });
            }
            else
            {
                return StatusCode(500, $"Failed to add topics: {errorMessage}");
            }
        }


        [HttpPost("AddMultipleTopic")]
        public IActionResult AddMultipleTopics([FromBody] AddMultipleTopicsRequest model)
        {
            // Validate input
            if (model == null || model.TopicNames == null || !model.TopicNames.Any())
            {
                return BadRequest("Invalid input data. Please provide a SubjectId and at least one TopicName.");
            }

            if (model.SubjectId <= 0)
            {
                return BadRequest("Invalid SubjectId. It must be greater than zero.");
            }

            // Map TopicNames into a list of CreateCourseTopics
            var topicsToAdd = model.TopicNames.Select(topicName => new CreateCourseTopics
            {
                SubjectId = model.SubjectId,
                TopicName = topicName
            }).ToList();

            // Pass the list to the database helper
            if (_dbHelper.AddMultipleTopics(topicsToAdd, out string errorMessage))
            {
                return Ok(new { Message = "Subject topics added successfully." });
            }
            else
            {
                return StatusCode(500, $"Failed to add topics: {errorMessage}");
            }
        }




        [HttpGet("GetTopicsBySubjectId/{subjectId}")]
        public IActionResult GetTopicsBySubjectId(int subjectId)
        {
            if (subjectId <= 0)
            {
                return BadRequest("Invalid Subject ID.");
            }

            var topics = _dbHelper.GetTopicsBySubjectId(subjectId);
            return Ok(topics);
        }

        [HttpPut("UpdateTopic")]
        public IActionResult UpdateTopic([FromBody] CourseTopicModel topic)
        {
            if (topic == null || topic.Id <= 0 || string.IsNullOrEmpty(topic.TopicName) || topic.SubjectId <= 0)
            {
                return BadRequest("Invalid input data.");
            }

            if (_dbHelper.UpdateTopic(topic, out string errorMessage))
            {
                return Ok("Topic updated successfully.");
            }
            else
            {
                return StatusCode(500, $"Failed to update topic: {errorMessage}");
            }
        }

        [HttpDelete("DeleteTopic/{id}")]
        public IActionResult DeleteTopic(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid topic ID.");
            }

            if (_dbHelper.DeleteTopic(id, out string errorMessage))
            {
                return Ok(new { Message = "Subject Topic deleted successfully" });
            }
            else
            {
                return StatusCode(500, $"Failed to delete topic: {errorMessage}");
            }

        }



        [HttpGet("GetCourseTopics")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT * FROM CourseTopics";
            var topics = await _dbHelper.GetDataAsync(query);
            return Ok(topics);
        }

        [HttpGet("GetByCourseTopicsID/{TopicsID}")]
        public IActionResult GetCourseTopicsByID(int TopicsID)
        {
            var topics = _dbHelper.GetCourseTopicsByID(TopicsID);
            if (topics == null)
            {
                return NotFound(new { Message = "CourseTopicsID row not found" });
            }
            return Ok(topics);
        }



        [HttpPut("UpdateByCourseTopicsId/{CourseTopicsId}")]
        public IActionResult UpdateCourseTopicsByID(int CourseTopicsId, [FromBody] CreateCourseTopics courseTopics)
        {
            if (courseTopics.TopicsID != CourseTopicsId)
            {
                return BadRequest(new { Message = "CourseTopics ID mismatch" });
            }

            _dbHelper.UpdateCourseTopicsByID(courseTopics);
            return Ok(new { Message = "CourseTopics row updated successfully" });
        }


    }
}
