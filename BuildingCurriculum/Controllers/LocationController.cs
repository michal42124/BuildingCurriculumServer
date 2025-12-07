using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BuildingCurriculum.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class LocationController : ControllerBase
	{
		private readonly LocationService _locationService;
		private readonly AddressService _addressService;

		private readonly IMapper _mapper;
		private readonly ILogger<LocationController> _logger;

		public LocationController(LocationService locationService, IMapper mapper, AddressService addressService, ILogger<LocationController> logger)
		{
			_locationService = locationService;
			_mapper = mapper;
			_logger = logger;
			_addressService = addressService;

		}


		// GET: api/<LocationController>
		[HttpGet]
		public async Task<ActionResult<List<LocationDTO>>> Get()
		{
			try
			{
				return _mapper.Map<List<LocationDTO>>(await _locationService.GetLocation());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}


		// GET api/<LocationController>/5
		[HttpGet("{id}")]

		public async Task<ActionResult<LocationDTO>> Get(int id)
		{
			try
			{
				return _mapper.Map<LocationDTO>(await _locationService.GetLocationByID(id));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();

			}
		}
		// POST api/<LocationController>
		[HttpPost]
		public async Task<ActionResult<LocationDTO>> Add([FromBody] LocationDTO locationDTO)
		{
			try
			{
				AddressDTO address = new AddressDTO();
				if (locationDTO.Address != null)
					address = _mapper.Map<AddressDTO>(_addressService.AddAddress(_mapper.Map<APP_Address>(locationDTO.Address)).Result);
				LocationDTO result = _mapper.Map<LocationDTO>(_locationService.AddLocation(_mapper.Map<APP_Location>(locationDTO)).Result);
				result.Address = address;
				result.AddressID = address.IDAddress;
				return result;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
		// PUT api/<LocationController>/5
		//[HttpPut("{id}")]
		//public void Put(int id, [FromBody] string value)
		//{
		//}

		// DELETE api/<LocationController>/5
		//[HttpDelete("{id}")]
		//public void Delete(int id)
		//{
		//}
	}
}
