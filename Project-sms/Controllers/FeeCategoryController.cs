using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    public class FeeCategoryController : ControllerBase
    {
        private readonly FeeCategoryDBH _feeCategoryDBH;

        public FeeCategoryController(FeeCategoryDBH feeCategoryDBH)
        {
            _feeCategoryDBH = feeCategoryDBH;
        }

        [HttpGet("FeeCategory")]
        public IActionResult GetStates()
        {
            var fees = _feeCategoryDBH.GetAllClasses();
            return Ok(fees);
        }


        [HttpPost("Add FeeCategory")]
        public IActionResult AddState([FromBody] CreateFeeCategory feeCategory)
        {
            _feeCategoryDBH.AddFeeCategory(feeCategory);
            return Ok(new { Message = "FeeCategory added successfully" });
        }


        [HttpDelete("DeleteFeeCategory/{FeeCategoryID}")]
        public IActionResult DeleteFeeCategory(int FeeCategoryID)
        {
            _feeCategoryDBH.DeleteFeeCategoryById(FeeCategoryID);
            return Ok(new { Message = "FeeCategory row deleted successfully" });
        }


        [HttpGet("GetFeeCategoryByID/{FeeCategoryID}")]
        public IActionResult GetFeeCategoryRow(int FeeCategoryID)
        {
            var fees = _feeCategoryDBH.GetFeeCategoryRowById(FeeCategoryID);
            if (fees == null)
            {
                return NotFound(new { Message = "FeeCategory row not found" });
            }
            return Ok(fees);
        }

        [HttpPut("UpdateFeeCategory/{FeeCategoryID}")]
        public IActionResult UpdateFeeCategory(int FeeCategoryID, [FromBody] CreateFeeCategory feeCategory)
        {
            if (feeCategory.FeeCategoryID != FeeCategoryID)
            {
                return BadRequest(new { Message = "FeeCategory ID mismatch" });
            }

            _feeCategoryDBH.UpdateFeeCategory(feeCategory);
            return Ok(new { Message = "FeeCategory row updated successfully" });
        }


    }
}
