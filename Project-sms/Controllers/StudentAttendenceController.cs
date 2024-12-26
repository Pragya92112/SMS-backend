using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class StudentAttendenceController : ControllerBase
    {
        private readonly StudentAttendenceDBH _studentAttendenceDBH;

        public StudentAttendenceController(StudentAttendenceDBH studentAttendenceDBH)
        {
            _studentAttendenceDBH = studentAttendenceDBH;
        }

        [HttpGet("GetAttendenceDetails/{enrollmentId}")]
        public async Task<IActionResult> GetStudents(string enrollmentId)
        {

            string query = @"
SELECT 
    cls.ClassName,
    sec.SectionName,
    sec.SectionId,
    cta.TeacherId,
    t.Name AS TeacherName
FROM 
    ClassTeacherAssignment cta
INNER JOIN 
    Classes cls ON cta.ClassId = cls.ClassId
INNER JOIN 
    Sections sec ON cta.SectionId = sec.SectionId
INNER JOIN 
    AddTeachers t ON cta.TeacherId = t.EnrollmentNumber
WHERE 
    cta.TeacherId = @TeacherId;";



            // Using the input parameter in the query
            var parameters = new Dictionary<string, object>
    {
        { "@TeacherId", enrollmentId }
    };

            var students = await _studentAttendenceDBH.GetDataAsync(query, parameters);
            return Ok(students);
        }


    }
}
