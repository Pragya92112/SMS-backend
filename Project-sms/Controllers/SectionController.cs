using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using static System.Collections.Specialized.BitVector32;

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

        [HttpGet("GetByClassId/{ClassId}")]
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

        [HttpDelete("{SectionId}")]
        public IActionResult DeleteSection(int SectionId)
        {
            _sectionDBH.DeleteSectionById(SectionId);
            return Ok(new { Message = "Sections row deleted successfully" });
        }

        [HttpGet("row/{SectionId}")]
        public IActionResult GetSectionRow(int SectionId)
        {
            var timetableRow = _sectionDBH.GetSectionRowById(SectionId);
            if (timetableRow == null)
            {
                return NotFound(new { Message = "Section row not found" });
            }
            return Ok(timetableRow);
        }


        [HttpPut("{SectionId}")]
        public IActionResult UpdateSection(int SectionId, [FromBody] CreateSection sections)
        {
            if (sections.SectionId != SectionId)
            {
                return BadRequest(new { Message = "Section ID mismatch" });
            }

            _sectionDBH.UpdateSection(sections);
            return Ok(new { Message = "Section row updated successfully" });
        }
    }
}

