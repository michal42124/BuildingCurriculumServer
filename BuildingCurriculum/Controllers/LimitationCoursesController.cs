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
	public class LimitationCoursesController : ControllerBase
	{
		private readonly LimitationCoursesService _limitationCoursesService;
		private readonly IMapper _mapper;
		private readonly ILogger<LimitationCoursesController> _logger;


		public LimitationCoursesController(LimitationCoursesService limitationCoursesService, IMapper mapper, ILogger<LimitationCoursesController> logger)
		{
			_logger = logger;
			_limitationCoursesService = limitationCoursesService;
			_mapper = mapper;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<LimitationCoursesDTO>> Get(int id)
		{
			try
			{
				return _mapper.Map<LimitationCoursesDTO>(await _limitationCoursesService.GetLimitationCoursesByID(id));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpGet]
		public async Task<ActionResult<List<LimitationCoursesDTO>>> Get()
		{
			try
			{
				return _mapper.Map<List<LimitationCoursesDTO>>(await _limitationCoursesService.GetLimitationCourses());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpPost]
		public async Task<ActionResult<LimitationCoursesDTO>> Add([FromBody] LimitationCoursesDTO LimitationCoursesDTO)
		{
			try
			{
				return _mapper.Map<LimitationCoursesDTO>(await _limitationCoursesService.AddLimitationCourses(_mapper.Map<APP_LimitationCourses>(LimitationCoursesDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}
