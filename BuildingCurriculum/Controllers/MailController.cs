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
	public class MailController : ControllerBase
	{

		private readonly MailService _mailService;
		private readonly IMapper _mapper;
		private readonly ILogger<MailController> _logger;

		public MailController(MailService mailService, IMapper mapper, ILogger<MailController> logger)
		{
			_mailService = mailService;
			_mapper = mapper;
			_logger = logger;
		}
		[HttpPost]
		public async Task<ActionResult<MailDTO>> Add([FromBody] MailDTO mailDTO)
		{
			try
			{
				return _mapper.Map<MailDTO>(await _mailService.AddMail(_mapper.Map<APP_Mail>(mailDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpGet]
		public async Task<ActionResult> sendEmail(string recipientAddress, string subject, string htmlContent, string plainTextContent)
		{
			try
			{
				return Ok(_mailService.sendEmail(recipientAddress, subject, htmlContent, plainTextContent));
			}
			catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
              
			}
		}
	}
}
