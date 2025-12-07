using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BuildingCurriculum.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AAAFlightController : ControllerBase
	{
		private readonly AAAFlightService _flightService;
		private readonly IMapper _mapper;
		private readonly ILogger<ActionController> _logger;
		public AAAFlightController(AAAFlightService flightService, IMapper mapper, ILogger<ActionController> logger)
		{
			_flightService = flightService;
			_mapper = mapper;
			_logger = logger;
		}


		[HttpGet("flight")]
		public async Task<ActionResult<List<AAAFlightModel>>> Get()
		{
			return _mapper.Map<List<AAAFlightModel>>(await _flightService.GetFlight());
		}




		
		//// GET api/<AAAFlightController>/5
		//[HttpGet("{id}")]
		//public string Get(int id)
		//{
		//	return "value";
		//}

		//// POST api/<AAAFlightController>
		//[HttpPost]
		//public void Post([FromBody] string value)
		//{
		//}

		//// PUT api/<AAAFlightController>/5
		//[HttpPut("{id}")]
		//public void Put(int id, [FromBody] string value)
		//{
		//}

		//// DELETE api/<AAAFlightController>/5
		//[HttpDelete("{id}")]
		//public void Delete(int id)
		//{
		//}
	}
}
