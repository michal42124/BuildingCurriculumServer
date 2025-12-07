using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
	[Route("api/[Controller]")]
	[ApiController]
	public class RegistrantRestrictionsController : ControllerBase
	{
		private readonly RegistrantRestrictionsService _registrantRestrictionsService;
		private readonly IMapper _mapper;
		private readonly ILogger<RegistrantRestrictionsController> _logger;
		public RegistrantRestrictionsController( RegistrantRestrictionsService registrantRestrictionsService,IMapper mapper, ILogger<RegistrantRestrictionsController> logger)
		{
			_registrantRestrictionsService= registrantRestrictionsService;
			_mapper= mapper;	
			_logger= logger;
		}

		[HttpPost]
		public async Task<ActionResult<RegistrantRestrictionsDTO>> Add([FromBody] RegistrantRestrictionsDTO registrantRestrictionsDTO)
		{
			try
			{
				return _mapper.Map<RegistrantRestrictionsDTO>(await _registrantRestrictionsService.AddRegistrantRestrictions(_mapper.Map<App_RegistrantRestrictions>(registrantRestrictionsDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}
