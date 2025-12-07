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
	public class MailDocumentController : ControllerBase
	{

		private readonly MailDocumentService _mailDocumentService;
		private readonly IMapper _mapper;
		private readonly ILogger<MailDocumentController> _logger;

		public MailDocumentController(MailDocumentService mailDocumentService, IMapper mapper, ILogger<MailDocumentController> logger)
		{
			_mailDocumentService = mailDocumentService;
			_mapper = mapper;
			_logger = logger;
		}
		[HttpPost]
		public async Task<ActionResult<MailDocumentDTO>> Add([FromBody] MailDocumentDTO mailDocumentDTO)
		{
			try
			{
				return _mapper.Map<MailDocumentDTO>(await _mailDocumentService.AddMailDocument(_mapper.Map<APP_MailDocument>(mailDocumentDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}

