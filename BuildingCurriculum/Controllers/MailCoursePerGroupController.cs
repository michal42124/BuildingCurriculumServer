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
	public class MailCoursePerGroupController : ControllerBase
	{

		private readonly MailCoursePerGroupService _mailCoursePerGroupService;
		private readonly IMapper _mapper;
		private readonly ILogger<MailCoursePerGroupController> _logger;

		public MailCoursePerGroupController(MailCoursePerGroupService mailCoursePerGroupService, IMapper mapper, ILogger<MailCoursePerGroupController> logger)
		{
			_mailCoursePerGroupService = mailCoursePerGroupService;
			_mapper = mapper;
			_logger = logger;
		}
		[HttpPost]
		public async Task<ActionResult<MailCoursePerGroupDTO>> AddMailCoursePerGroup([FromBody] MailCoursePerGroupDTO mailCoursePerGroupDTO)
		{
			try
			{
				return _mapper.Map<MailCoursePerGroupDTO>(await _mailCoursePerGroupService.AddMailCoursePerGroup(_mapper.Map<APP_MailCoursePerGroup>(mailCoursePerGroupDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}

