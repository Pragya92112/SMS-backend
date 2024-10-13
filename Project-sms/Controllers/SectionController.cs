using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class SectionController : ControllerBase
    {
        private readonly SectionDBH _sectionDBH;

        public SectionController(SectionDBH sectionDBH)
        {
            _sectionDBH = sectionDBH;
        }

        [HttpGet("{ClassId}")]
        public IActionResult GetSections(int ClassId)
        {
            var section = _sectionDBH.GetSectionByID(ClassId);
            return Ok(section);
        }

        [HttpPost("Add Sections")]
        public IActionResult AddSections([FromBody] CreateSection sections)
        {
            _sectionDBH.AddSection(sections);
            return Ok(new { Message = "Sections added successfully" });
        }
    }
}

