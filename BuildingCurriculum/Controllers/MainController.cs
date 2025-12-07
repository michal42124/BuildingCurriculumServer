using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly MainService _mainService;
        private readonly IMapper _mapper;
        private readonly ILogger<MainController> _logger;






        public MainController(MainService mainService, IMapper mapper, ILogger<MainController> logger)
        {
            _mainService = mainService;
            _mapper = mapper;
            _logger = logger;
        }



       // GET: api/<T_CourseFieldController>/5

        [HttpGet("RestrictionType/{id}")]
        public async Task<ActionResult<RestrictionTypeDTO>> GetRestrictionTypeByID(int id)
        {
            try
            {
                return _mapper.Map<RestrictionTypeDTO>(await _mainService.GetRestrictionTypeByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FieldDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map< FieldDTO>(await _mainService.GetRestrictionTypeByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetField{id}")]
        public async Task<ActionResult<FieldDTO>> GetField(int id)
        {
            try
            {
                return _mapper.Map<FieldDTO>(await _mainService.GetFieldByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // GET api/<T_CourseFieldController>
        [HttpGet("RestrictionType")]
        public async Task<ActionResult<List<RestrictionTypeDTO>>> GetRestrictionType()
        {
            try
            {
                return _mapper.Map<List<RestrictionTypeDTO>>(await _mainService.GetRestrictionType());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("CourseField/{id}")]
        public async Task<ActionResult<CourseFieldDTO>> GetCourseFieldByID(short id)
        {
            try
            {
                return _mapper.Map<CourseFieldDTO>(await _mainService.GetCourseFieldByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet("CourseField")]
        public async Task<ActionResult<List<CourseFieldDTO>>> GetCourseField()
        {
            try
            {
                return _mapper.Map<List<CourseFieldDTO>>(await _mainService.GetCourseField());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet]
        public async Task<ActionResult<List<FieldDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<FieldDTO>>(await _mainService.GetField());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("EventsType")]
        public async Task<ActionResult<List<EventsTypeDTO>>> GetEventsType()
        {
            try
            {
                return _mapper.Map<List<EventsTypeDTO>>(await _mainService.GetEventsType());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

    }
}
