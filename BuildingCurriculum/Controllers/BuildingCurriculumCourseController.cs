using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class BuildingCurriculumCourseController : ControllerBase
    {
        private readonly BuildingCurriculumCourseService _buildingCurriculumCourseService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumCourseController> _logger;


        public BuildingCurriculumCourseController(BuildingCurriculumCourseService buildingCurriculumCourseService, IMapper mapper, ILogger<BuildingCurriculumCourseController> logger)
        {
            _logger = logger;
            _buildingCurriculumCourseService = buildingCurriculumCourseService;
            _mapper = mapper;
        }

         [HttpGet("{id}")]
        public async Task<ActionResult<BuildingCurriculumCourseDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumCourseDTO>(await _buildingCurriculumCourseService.GetBuildingCurriculumCourseByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumCourseDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumCourseDTO>>(await _buildingCurriculumCourseService.GetBuildingCurriculumCourse());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumCourseDTO>> Add([FromBody] BuildingCurriculumCourseDTO buildingCurriculumDTO)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumCourseDTO>(await _buildingCurriculumCourseService.AddBuildingCurriculumCourse(_mapper.Map<APP_BuildingCurriculumCourse>(buildingCurriculumDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetGroupSemesterPerCourseByBuildingCurriculumId/{buildingCurriculumId}")]
        public async Task<ActionResult<List<GroupSemesterPerCourseDTO>>> GetGroupSemesterPerCourseByBuildingCurriculumId(int buildingCurriculumId)
        {
            try
            {
                return _mapper.Map<List<GroupSemesterPerCourseDTO>>(await _buildingCurriculumCourseService.GetGroupSemesterPerCourseByBuildingCurriculumId(buildingCurriculumId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
