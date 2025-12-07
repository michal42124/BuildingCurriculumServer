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
    public class CourseConditionRestrictionController : Controller
    {
        private CourseConditionRestrictionService _courseConditionRestrictionService;
        private IMapper _mapper;
        private readonly ILogger<CourseConditionRestrictionController> _logger;

        public CourseConditionRestrictionController(CourseConditionRestrictionService courseConditionRestrictionService, IMapper mapper, ILogger<CourseConditionRestrictionController> logger)
        {
            _courseConditionRestrictionService = courseConditionRestrictionService;
            _mapper = mapper;
            _logger = logger;
        }
        [HttpGet]
        public async Task<ActionResult<List<CourseConditionRestrictionDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<CourseConditionRestrictionDTO>>(await _courseConditionRestrictionService.GetCourseConditionRestrictions());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseConditionRestrictionDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<CourseConditionRestrictionDTO>(await _courseConditionRestrictionService.GetCourseConditionRestrictionsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();

            }
        }

        [HttpPost]
        public async Task<ActionResult<CourseConditionRestrictionDTO>> Add([FromBody] CourseConditionRestrictionDTO courseConditionRestrictionDTO)
        {
            try
            {
                return _mapper.Map<CourseConditionRestrictionDTO>(await _courseConditionRestrictionService.AddCourseRestrictions(_mapper.Map<APP_CourseConditionRestriction>(courseConditionRestrictionDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

    }
}
