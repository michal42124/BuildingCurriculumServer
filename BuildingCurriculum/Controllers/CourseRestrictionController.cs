using AutoMapper;
using BCBL;
using BCDAL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseRestrictionController : Controller
    {
        private CourseRestrictionService _courseRestrictionService;
        private IMapper _mapper;
        private readonly ILogger<CourseRestrictionController> _logger;

        public CourseRestrictionController(CourseRestrictionService courseRestrictionService, IMapper mapper,ILogger<CourseRestrictionController>logger)
        {
            _courseRestrictionService = courseRestrictionService;
            _mapper = mapper;
            _logger = logger;
        }
        [HttpGet]
        public async Task<ActionResult<List<CourseRestrictionDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<CourseRestrictionDTO>>(await _courseRestrictionService.GetCourseRestrictions());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseRestrictionDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<CourseRestrictionDTO>(await _courseRestrictionService.GetCourseRestrictionsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();

            }
        }

        [HttpPost]
        public async Task<ActionResult<CourseRestrictionDTO>> Add([FromBody] CourseRestrictionDTO courseRestrictionDTO)
        {
            try
            {
                return _mapper.Map<CourseRestrictionDTO>(await _courseRestrictionService.AddCourseRestrictions(_mapper.Map<APP_CourseRestrictions>(courseRestrictionDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

    }
}
