using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class BuildingCurriculumDayController : ControllerBase
    {
        private readonly BuildingCurriculumDayService _buildingCurriculumDayService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumDayController> _logger;


        public BuildingCurriculumDayController(BuildingCurriculumDayService buildingCurriculumDayService, IMapper mapper, ILogger<BuildingCurriculumDayController> logger)
        {
            _logger = logger;
            _buildingCurriculumDayService = buildingCurriculumDayService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingCurriculumDayDTO>> Get(int id)
        {
            try
            {
                var result=_mapper.Map<BuildingCurriculumDayDTO>(await _buildingCurriculumDayService.GetBuildingCurriculumDayByID(id));
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumDayDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumDayDTO>>(await _buildingCurriculumDayService.GetBuildingCurriculumDay());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumDayDTO>> Add([FromBody] BuildingCurriculumDayDTO buildingCurriculumDTO)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumDayDTO>(await _buildingCurriculumDayService.AddBuildingCurriculumDay(_mapper.Map<APP_BuildingCurriculumDay>(buildingCurriculumDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetDayByBuildingCurriculumId/{buildingCurriculumId}")]
        public async Task<ActionResult<List<BuildingCurriculumDayDTO>>> GetDayByBuildingCurriculumId(int buildingCurriculumId)
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumDayDTO>>(await _buildingCurriculumDayService.GetDayByBuildingCurriculumId(buildingCurriculumId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
