using AutoMapper;
using BCBL;
using BCDAL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BuildingCurriculumStudentController : ControllerBase
    {
        private readonly BuildingCurriculumStudentService _buildingCurriculumStudentService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumStudentController> _logger;


        public BuildingCurriculumStudentController(BuildingCurriculumStudentService buildingCurriculumStudentService, IMapper mapper, ILogger<BuildingCurriculumStudentController> logger)
        {
            _logger = logger;
            _buildingCurriculumStudentService = buildingCurriculumStudentService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingCurriculumStudentDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumStudentDTO>(await _buildingCurriculumStudentService.GetBuildingCurriculumStudentByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumStudentDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumStudentDTO>>(await _buildingCurriculumStudentService.GetBuildingCurriculumStudent());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumStudentDTO>> Add([FromBody] BuildingCurriculumStudentDTO buildingCurriculumStudentDTO)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumStudentDTO>(await _buildingCurriculumStudentService.AddBuildingCurriculumStudent(_mapper.Map<APP_BuildingCurriculumStudent>(buildingCurriculumStudentDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }



}