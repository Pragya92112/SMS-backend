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
    }
}

