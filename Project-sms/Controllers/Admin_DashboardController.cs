using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class Admin_DashboardController : ControllerBase
    {
        private readonly DatabaseHelper _databaseHelper;

        public Admin_DashboardController (DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        [HttpGet("GetTotalTeachers")]
        public async Task<IActionResult> GetTotalTeachers()
        {
            string query = "SELECT COUNT(*) AS TotalTeachers FROM AddTeachers;";
            var teacher = await _databaseHelper.GetDataAsync(query);
            return Ok(teacher);
        }


        [HttpGet("GetTotalMaleandFemale")]
        public async Task<IActionResult> GetTotalMaleandFemale()
        {
            string query = "SELECT Gender, COUNT(*) AS TotalTeachers FROM  AddTeachers GROUP BY  Gender;;";
            var maleandfemale = await _databaseHelper.GetDataAsync(query);
            return Ok(maleandfemale);
        }





        [HttpGet("GetTotalStudents")]
        public async Task<IActionResult> GetTotalStudents()
        {
            string query = "SELECT COUNT(*) AS TotalStudents FROM RegisterStudent;";
            var student = await _databaseHelper.GetDataAsync(query);
            return Ok(student);
        }



        [HttpGet("GetTotalMaleandFemaleinStudents")]
        public async Task<IActionResult> GetTotalMaleandFemaleinStudents()
        {
            string query = "SELECT Gender, COUNT(*) AS TotalStudents FROM  RegisterStudent GROUP BY  Gender;;";
            var maleandfemale = await _databaseHelper.GetDataAsync(query);
            return Ok(maleandfemale);
        }
    }
}
