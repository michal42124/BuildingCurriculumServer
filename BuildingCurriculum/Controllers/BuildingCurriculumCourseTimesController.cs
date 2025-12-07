using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingCurriculumCourseTimesController : ControllerBase
    {
        private readonly BuildingCurriculumCourseTimesService _buildingCurriculumCourseTimesService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumCourseTimesController> _logger;

        public BuildingCurriculumCourseTimesController(BuildingCurriculumCourseTimesService buildingCurriculumCourseTimesService, IMapper mapper, ILogger<BuildingCurriculumCourseTimesController> logger)
        {
            _buildingCurriculumCourseTimesService = buildingCurriculumCourseTimesService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("GetCourseTimesByGroupSemesterId/{groupSemesterId}")]
        public async Task<ActionResult<List<BuildingCurriculumCourseTimesDTO>>> GetCourseTimesByGroupSemesterId(int groupSemesterId)
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumCourseTimesDTO>>(await _buildingCurriculumCourseTimesService.GetBuildingCurriculumCourseTimesByGroupSemesterId(groupSemesterId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet("GetAllCourseTimesIncludeGroupSemester/{buildingCurriculumId}")]
        public async Task<ActionResult<List<BuildingCurriculumCourseTimesDTO>>> GetAllCourseTimesIncludeGroupSemester(int buildingCurriculumId)
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumCourseTimesDTO>>(await _buildingCurriculumCourseTimesService.GetAllBuildingCurriculumCourseTimesIncludeGroupSemesterPerCourse(buildingCurriculumId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
