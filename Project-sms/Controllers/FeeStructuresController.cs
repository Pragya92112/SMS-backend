using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    public class FeeStructuresController : Controller
    {
        private readonly FeeStructuresDBH _feeStructuresDBH;

        public FeeStructuresController(FeeStructuresDBH feeStructuresDBH)
        {
            _feeStructuresDBH = feeStructuresDBH;
        }

        [HttpGet("GetFeeStructures/{ClassId,FeeCategoryID}")]
        public IActionResult GetFeeStructuresByID(int ClassId, int FeeCategoryID)
        {
            var fees = _feeStructuresDBH.GetFeeStructursByID(ClassId, FeeCategoryID);
            return Ok(fees);
        }


        [HttpPost("Add FeeStructures")]
        public IActionResult AddFeeStructures([FromBody] CreateFeeStructures feeStructures)
        {
            _feeStructuresDBH.AddFeeStructures(feeStructures);
            return Ok(new { Message = "FeeStructures added successfully" });
        }

        [HttpDelete("DeleteFeeStructures/{FeeStructureID}")]
        public IActionResult DeleteFeeStructures(int FeeStructureID)
        {
            _feeStructuresDBH.DeleteFeeStructuresById(FeeStructureID);
            return Ok(new { Message = "FeeStructures row deleted successfully" });
        }


        [HttpGet("GetFeeStructuresByID/{FeeStructureID}")]
        public IActionResult GetFeeStructursRow(int FeeStructureID)
        {
            var fees = _feeStructuresDBH.GetFeeStructuresRowById(FeeStructureID);
            if (fees == null)
            {
                return NotFound(new { Message = "FeeStructures row not found" });
            }
            return Ok(fees);
        }


        [HttpPut("UpdateFeeStructurs/{FeeStructureID}")]
        public IActionResult UpdateFeeStructures(int FeeStructureID, [FromBody] CreateFeeStructures feeStructures)
        {
            if (feeStructures.FeeStructureID != FeeStructureID)
            {
                return BadRequest(new { Message = "FeeStructures ID mismatch" });
            }

            _feeStructuresDBH.UpdateFeeStructures(feeStructures);
            return Ok(new { Message = "FeeStructures row updated successfully" });
        }

    }
}
