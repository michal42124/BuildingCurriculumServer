using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DaysController : ControllerBase
	{


		private readonly DaysService _daysService;
		private readonly IMapper _mapper;
		private readonly ILogger<DaysController> _logger;

		public DaysController(DaysService daysService, IMapper mapper, ILogger<DaysController> logger)
		{
			_daysService = daysService;
			_mapper = mapper;
			_logger = logger;
		}

		[HttpGet]
		public async Task<ActionResult<List<DaysDTO>>> GetDays()
		{
			try
			{
				return _mapper.Map<List<DaysDTO>>(await _daysService.GetDays());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}
