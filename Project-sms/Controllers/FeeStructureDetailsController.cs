using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    
    [ApiController]
    public class FeeStructureDetailsController : ControllerBase
    {
        private readonly FeeStructureDetailsDBH _feeStructureDetailsDBH;

        public FeeStructureDetailsController(FeeStructureDetailsDBH feeStructureDetailsDBH)
        {
            _feeStructureDetailsDBH = feeStructureDetailsDBH;
        }

        [HttpGet("GetFeeStructuredetails/{FeeStructureID,FeeCategoryID}")]
        public IActionResult GetFeeStructureDetailsByID(int FeeStructureID,int FeeCategoryID)
        {
            var fees = _feeStructureDetailsDBH.GetFeeStructureDetailsByID(FeeStructureID,FeeCategoryID);
            return Ok(fees);
        }


        [HttpPost("Add FeeStructuredetails")]
        public IActionResult AddFeeStructuredetails([FromBody] CreateFeeStructureDetails feeStructureDetails)
        {
            _feeStructureDetailsDBH.AddFeeStructureDetails(feeStructureDetails);
            return Ok(new { Message = "FeeStructuredetails added successfully" });
        }

        [HttpDelete("DeleteFeeStructuredetails/{FeeStructureDetailID}")]
        public IActionResult DeleteFeeStructureDetail(int FeeStructureDetailID)
        {
            _feeStructureDetailsDBH.DeleteFeeStructureDetailsById(FeeStructureDetailID);
            return Ok(new { Message = "FeeStructureDetails row deleted successfully" });
        }


        [HttpGet("GetFeeStructuredetailsByID/{FeeStructureDetailID}")]
        public IActionResult GetFeeStructuredetailsRow (int FeeStructureDetailID)
        {
            var fees = _feeStructureDetailsDBH.GetFeeStructureDetailsRowById(FeeStructureDetailID);
            if (fees == null)
            {
                return NotFound(new { Message = "FeeStructureDetails row not found" });
            }
            return Ok(fees);
        }


        [HttpPut("UpdateFeeStructureDetails/{FeeStructureDetailID}")]
        public IActionResult UpdateFeeStructureDetails(int FeeStructureDetailID, [FromBody] CreateFeeStructureDetails feeStructureDetails)
        {
            if (feeStructureDetails.FeeStructureDetailID != FeeStructureDetailID)
            {
                return BadRequest(new { Message = "FeeStructureDetails ID mismatch" });
            }

            _feeStructureDetailsDBH.UpdateFeeStructureDetails(feeStructureDetails);
            return Ok(new { Message = "FeeStructureDetails row updated successfully" });
        }



    }
}
