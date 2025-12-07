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
    public class GroupSemesterPerCourseController : ControllerBase
    {
       
        private readonly GroupSemesterPerCourseService _groupSemesterPerCourseService;
        private readonly IMapper _mapper;
        private readonly ILogger<GroupSemesterPerCourseController> _logger;

        public GroupSemesterPerCourseController(GroupSemesterPerCourseService groupSemesterPerCourseService, IMapper mapper, ILogger<GroupSemesterPerCourseController> logger)
        {
            _logger = logger;
            _groupSemesterPerCourseService = groupSemesterPerCourseService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GroupSemesterPerCourseDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<GroupSemesterPerCourseDTO>(await _groupSemesterPerCourseService.GetGroupSemesterPerCourseByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<GroupSemesterPerCourseDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<GroupSemesterPerCourseDTO>>(await _groupSemesterPerCourseService.GetGroupSemesterPerCourse());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<GroupSemesterPerCourseDTO>> Add([FromBody] GroupSemesterPerCourseDTO groupSemesterPerCourseDTO)
        {
            try
            {
                return _mapper.Map<GroupSemesterPerCourseDTO>(await _groupSemesterPerCourseService.AddGroupSemesterPerCourse(_mapper.Map<APP_GroupSemesterPerCourse>(groupSemesterPerCourseDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
