using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictController : ControllerBase
    {
        private readonly DistrictRepository _districtRepository;

        public DistrictController(DistrictRepository districtRepository)
        {
            _districtRepository = districtRepository;
        }

        [HttpGet("{stateId}")]
        public IActionResult GetDistrictsByStateId(int stateId)
        {
            var districts = _districtRepository.GetDistrictsByStateId(stateId);
            return Ok(districts);
        }

        //[HttpPost]
        //public IActionResult AddDistrict([FromBody] District district)
        //{
        //    _districtRepository.AddDistrict(district);
        //    return Ok(new { Message = "District added successfully" });
        //}
    }
}
