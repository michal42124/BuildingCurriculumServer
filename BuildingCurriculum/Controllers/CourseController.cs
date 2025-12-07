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
    public class CourseController : ControllerBase
    {
        private readonly CourseService _courseService;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseController> _logger;


        public CourseController(CourseService courseService, IMapper mapper, ILogger<CourseController> logger)
        {
            _logger = logger;
            _courseService = courseService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<CourseDTO>(await _courseService.GetCourseByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<CourseDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<CourseDTO>>(await _courseService.GetCourse());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<CourseDTO>> Add([FromBody] CourseDTO courseDTO)
        {
            try
            {
                var course = await _courseService.AddCourse(_mapper.Map<APP_Course>(courseDTO));
                if (course is null)
                    return NotFound();
                return _mapper.Map<CourseDTO>(await _courseService.GetCourseByID(courseDTO.IDCourse));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
            //try
            //{
            //    return _mapper.Map<CourseDTO>(await _courseService.AddCourse(_mapper.Map<APP_Course>(courseDTO)));
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex.Message);
            //    return BadRequest();
            //}
        }

    }
}
