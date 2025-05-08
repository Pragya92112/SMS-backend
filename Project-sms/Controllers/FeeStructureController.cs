using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Collections.Generic;

namespace Project_sms.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeeStructureController : ControllerBase
    {
        private readonly FeeStructureDBH _feeStructureDBH;

        public FeeStructureController(FeeStructureDBH feeStructureDBH)
        {
            _feeStructureDBH = feeStructureDBH;
        }

        [HttpPost("AddFeeStructure")]
        public IActionResult AddFeeStructure([FromBody] FeeStructure model)
        {
            _feeStructureDBH.Add(model);
            return Ok(new { message = "Fee structure added successfully." });

        }

        [HttpGet("GetAllFeeStructure")]
        public IActionResult GetAll()
        {
            var list = _feeStructureDBH.GetAll();
            return Ok(list);
        }

        [HttpGet("GetAllFeeStructures")]
        public IActionResult GetAllFeeStructures()
        {
            var result = _feeStructureDBH.GetAll();
            return Ok(result);
        }


        [HttpPut("UpdateFeeStructure/{id}")]
        public IActionResult Update(int id, [FromBody] FeeStructure model)
        {
            if (id != model.FeeStructureId)
                return BadRequest("ID mismatch");

            _feeStructureDBH.Update(model);
            return Ok("Fee structure updated successfully.");
        }

        [HttpDelete("DeleteFeeStructure/{id}")]
        public IActionResult Delete(int id)
        {
            var result = _feeStructureDBH.Delete(id);
            return result ? Ok("Deleted successfully.") : NotFound("Record not found");
        }


        [HttpGet("GetByClassId/{classId}")]
        public IActionResult GetByClassId(int classId)
        {
            var result = _feeStructureDBH.GetByClassId(classId);
            return result != null ? Ok(result) : NotFound("Fee structure not found for the specified ClassId.");
        }

    }
}
