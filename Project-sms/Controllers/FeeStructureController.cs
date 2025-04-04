using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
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

        [HttpGet("GetFeeStructureBy{ClassId}")]
        public IActionResult GetFeeStructure(int ClassId)
        {
            var section = _feeStructureDBH.GetFeeStructureByClassId(ClassId);
            return Ok(section);
        }
    }
}
