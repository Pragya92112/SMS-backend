using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseTopicsController : ControllerBase
    {
        private readonly CourseTopicsDBH _courseTopicsDBH;

        public CourseTopicsController(CourseTopicsDBH courseTopicsDBH)
        {
            _courseTopicsDBH = courseTopicsDBH;
        }

        [HttpGet("{SubjectId}")]
        public IActionResult GetCourseTopics(int SubjectId)
        {
            var subject = _courseTopicsDBH.GetCourseTopicsByID(SubjectId);
            return Ok(subject);
        }

        [HttpPost("Add CourseTopics")]
        public IActionResult AddCourseTopics([FromBody] CreateCourseTopics courseTopics)
        {
            _courseTopicsDBH.AddCourseTopics(courseTopics);
            return Ok(new { Message = "CourseTopics added successfully" });
        }


        [HttpDelete("{CourseTopicsId}")]
        public IActionResult DeleteCourseTopics(int SubjectId)
        {
            _courseTopicsDBH.DeleteCourseTopicsById(SubjectId);
            return Ok(new { Message = "CourseTopics row deleted successfully" });
        }

        [HttpGet("row/{TopicsID}")]
        public IActionResult GetTimeTableRow(int SubjectId)
        {
            var timetableRow = _courseTopicsDBH.GetCourseTopicsRowById(SubjectId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "CourseTopics row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{TopicsID}")]
        public IActionResult UpdateCourseTopics(int SubjectId, [FromBody] CreateCourseTopics courseTopics)
        {
            if (courseTopics.SubjectId != SubjectId)
            {
                return BadRequest(new { Message = "CourseTopics ID mismatch" });
            }

            _courseTopicsDBH.UpdateCourseTopics(courseTopics);
            return Ok(new { Message = "CourseTopics row updated successfully" });
        }


    }
}

