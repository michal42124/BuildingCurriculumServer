using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class RegistrantCitiesController : ControllerBase
	{
		private readonly RegistrantCitiesService _registrantCitiesService;
		private readonly IMapper _mapper;
		private readonly ILogger<RegistrantCitiesController> _logger;
		public RegistrantCitiesController(RegistrantCitiesService registrantCitiesService, IMapper mapper, ILogger<RegistrantCitiesController> logger)
		{
			_registrantCitiesService= registrantCitiesService;
			_mapper= mapper;
			_logger = logger;
	
		}

		[HttpPost]
		public async Task<ActionResult<List<RegistrantCitiesDTO>>> Add([FromBody] List<RegistrantCitiesDTO> registrantCitiesDTO)
		{
			try
			{
				return _mapper.Map<List<RegistrantCitiesDTO>>(await _registrantCitiesService.AddRegistrantCities(_mapper.Map<List<App_RegistrantCities>>(registrantCitiesDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}
