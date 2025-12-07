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
    public class GeneralRestrictionsController : ControllerBase
    {
		private readonly GeneralRestrictionsService _generalRestrictionsService;
		private readonly IMapper _mapper;
		private readonly ILogger<GeneralRestrictionsController> _logger;


		public GeneralRestrictionsController(GeneralRestrictionsService generalRestrictionsService, IMapper mapper, ILogger<GeneralRestrictionsController> logger)
		{
			_logger = logger;
			_generalRestrictionsService = generalRestrictionsService;
			_mapper = mapper;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<GeneralRestrictionsDTO>> Get(int id)
		{
			try
			{
				return _mapper.Map<GeneralRestrictionsDTO>(await _generalRestrictionsService.GetGeneralRestrictionsByID(id));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpGet]
		public async Task<ActionResult<List<GeneralRestrictionsDTO>>> Get()
		{
			try
			{
				return _mapper.Map<List<GeneralRestrictionsDTO>>(await _generalRestrictionsService.GetGeneralRestrictions());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpPost]
		public async Task<ActionResult<GeneralRestrictionsDTO>> Add([FromBody] GeneralRestrictionsDTO GeneralRestrictionsDTO)
		{
			try
			{
				return _mapper.Map<GeneralRestrictionsDTO>(await _generalRestrictionsService.AddGeneralRestrictions(_mapper.Map<APP_GeneralRestrictions>(GeneralRestrictionsDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}
