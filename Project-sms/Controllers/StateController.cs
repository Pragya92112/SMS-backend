using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly StateRepository _stateRepository;

        public StateController(StateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        [HttpGet]
        public IActionResult GetStates()
        {
            var states = _stateRepository.GetAllStates();
            return Ok(states);
        }

        //[HttpPost]
        //public IActionResult AddState([FromBody] State state)
        //{
        //    _stateRepository.AddState(state);
        //    return Ok(new { Message = "State added successfully" });
        //}
    }
}
