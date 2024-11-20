using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    public class FeeStructureController : ControllerBase
    {
        private readonly FeeStructureDBH _feeStructureDBH;

        public FeeStructureController(FeeStructureDBH feeStructureDBH)
        {
            _feeStructureDBH = feeStructureDBH;
        }

        [HttpGet("FeeStructure/{ClassId}")]
        public IActionResult GetFeeStructure(int ClassId)
        {
            var fees = _feeStructureDBH.GetFeeStructureByID(ClassId);
            return Ok(fees);
        }


        [HttpPost("Add FeeStructure")]
        public IActionResult AddFeeStructure([FromBody] CreateFeeStructure feeStructure)
        {
            _feeStructureDBH.AddFeeStructure(feeStructure);
            return Ok(new { Message = "FeeStructure added successfully" });
        }


        [HttpDelete("DeleteFeeStructureByID/{FeeStructureID}")]
        public IActionResult DeleteFeeStructure(int FeeStructureID)
        {
            _feeStructureDBH.DeleteFeeStructureById(FeeStructureID);
            return Ok(new { Message = "FeeStructure row deleted successfully" });
        }


        [HttpGet("GetFeeStructureByID/{FeeStructureID}")]
        public IActionResult GetTimeTableRow(int FeeStructureID)
        {
            var fees = _feeStructureDBH.GetFeeStructureRowById(FeeStructureID);
            if (fees == null)
            {
                return NotFound(new { Message = "FeeStructure row not found" });
            }
            return Ok(fees);
        }


        [HttpPut("UpdateFeeStructureDetails/{FeeStructureID}")]
        public IActionResult UpdateFeeStructure(int FeeStructureID, [FromBody] CreateFeeStructure feeStructure)
        {
            if (feeStructure.FeeStructureID != FeeStructureID)
            {
                return BadRequest(new { Message = "FeeStructure ID mismatch" });
            }

            _feeStructureDBH.UpdateFeeStructure(feeStructure);
            return Ok(new { Message = "FeeStructure row updated successfully" });
        }



    }
}
