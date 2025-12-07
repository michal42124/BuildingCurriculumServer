using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly AddressService _AdressService;
        private readonly IMapper _mapper;
        private readonly ILogger<AddressController> _logger;

        public AddressController(AddressService adressService, IMapper mapper, ILogger<AddressController> logger)
        {
            _AdressService = adressService;
            _mapper = mapper;
            _logger = logger;
        }

        // GET: api/<AdressController>
        [HttpGet("street")]

        public async Task<ActionResult<List<StreetDTO>>> GetStreet()
        {
            try
            {
                return _mapper.Map<List<StreetDTO>>(await _AdressService.GetStreets());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // GET api/<AdressController>/5
        [HttpGet("street/{cityID}")]
        //id of the city
        public async Task<ActionResult<List<StreetDTO>>> GetStreetsById(int cityID)
        {
            try
            {
                return _mapper.Map<List<StreetDTO>>(await _AdressService.GetStreetsByCityID(cityID));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // POST api/<AdressController>
        [HttpPost]
        public async Task<ActionResult<AddressDTO>> Post(AddressDTO _APP_AddressDTO)
        {
            try
            {
                var checkAddress = _mapper.Map<APP_Address>(_APP_AddressDTO);
				var adress = _AdressService.AddAddress(_mapper.Map<APP_Address>(_APP_AddressDTO)).Result;
                if (adress is null)
                    return NotFound();
                return _mapper.Map<AddressDTO>(adress);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        // GET: api/<CityController>
        [HttpGet("cities")]
        public async Task<ActionResult<List<CityDTO>>> GetCities()
        {
            try
            {
                List<TAB_City> cities = await _AdressService.GetCities();
                return _mapper.Map<List<CityDTO>>(cities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
	
		// GET api/<CityController>/5
		[HttpGet("City/{id}")]
        public async Task<ActionResult<CityDTO>> GetCityById(int id)
        {
            try
            {
                return _mapper.Map<CityDTO>(await _AdressService.GetCityByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

       
    }
}
