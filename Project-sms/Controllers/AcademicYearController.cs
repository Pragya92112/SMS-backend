using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class AcademicYearController : ControllerBase
    {
        private readonly AcademicYearDBH _academicYearDBH;

        public AcademicYearController(IConfiguration configuration)
        {
           //_academicYearDBH = new AcademicYearDBH(configuration);
            _academicYearDBH = new AcademicYearDBH(configuration.GetConnectionString("DefaultConnection"));
        }

       
        [HttpGet("GetAcedmicYear")]
        public IActionResult GetAllAcademicYears()
        {
            List<AcademicYear> academicYears = _academicYearDBH.GetAllAcademicYears();
            return Ok(academicYears);
        }

       
        [HttpGet("GetAcedmicYearById/{id}")]
        public IActionResult GetAcademicYearById(int id)
        {
            AcademicYear academicYear = _academicYearDBH.GetAcademicYearById(id);
            if (academicYear == null)
                return NotFound("Academic year not found");
            return Ok(academicYear);
        }

        
        [HttpPost("AddAcadmicYear")]
        public IActionResult AddAcademicYear([FromBody] AcademicYear academicYear)
        {
            if (academicYear == null)
                return BadRequest("Invalid data");

            bool isAdded = _academicYearDBH.AddAcademicYear(academicYear);
            if (!isAdded)
                return StatusCode(500, "Error adding academic year");

            return Ok("Academic Year added successfully");
        }

        
        [HttpPut("UpdateAcadmicYear/{id}")]
        public IActionResult UpdateAcademicYear(int id, [FromBody] AcademicYear academicYear)
        {
            if (academicYear == null || id != academicYear.AcademicYearID)
                return BadRequest("Invalid data");

            bool isUpdated = _academicYearDBH.UpdateAcademicYear(academicYear);
            if (!isUpdated)
                return NotFound("Academic year not found");

            return Ok("Academic Year updated successfully");
        }

        
        [HttpDelete("DeleteAcadmicYear/{id}")]
        public IActionResult DeleteAcademicYear(int id)
        {
            bool isDeleted = _academicYearDBH.DeleteAcademicYear(id);
            if (!isDeleted)
                return NotFound("Academic year not found");

            return Ok("Academic Year deleted successfully");
        }
    }
}
