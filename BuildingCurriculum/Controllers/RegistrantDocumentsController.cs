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
	public class RegistrantDocumentsController : ControllerBase
	{
		private readonly RegistrantDocumentsService _registrantDocumentsService;
		private readonly IMapper _mapper;
		private readonly ILogger<RegistrantDocumentsController> _logger;
		public RegistrantDocumentsController(RegistrantDocumentsService registrantDocumentsService, IMapper mapper, ILogger<RegistrantDocumentsController> logger)
		{
			_registrantDocumentsService = registrantDocumentsService;
			_mapper = mapper;
			_logger = logger;

		}

		[HttpPost]
		public async Task<ActionResult<List<RegistrantDocumentsDTO>>> Add([FromBody] List<RegistrantDocumentsDTO> registrantDocumentsDTO)
		{
			try
			{
				return _mapper.Map<List<RegistrantDocumentsDTO>>(await _registrantDocumentsService.AddRegistrantDocuments(_mapper.Map<List<App_RegistrantDocuments>>(registrantDocumentsDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
			
		}
	}
}
