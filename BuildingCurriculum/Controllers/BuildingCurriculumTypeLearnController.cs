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
    public class BuildingCurriculumTypeLearnController : ControllerBase
    {
        private readonly BuildingCurriculumTypeLearnService _buildingCurriculumTypeLearnService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumTypeLearnController> _logger;


        public BuildingCurriculumTypeLearnController(BuildingCurriculumTypeLearnService buildingCurriculumTypeLearnService, IMapper mapper, ILogger<BuildingCurriculumTypeLearnController> logger)
        {
            _logger = logger;
            _buildingCurriculumTypeLearnService = buildingCurriculumTypeLearnService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingCurriculumTypeLearnDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumTypeLearnDTO>(await _buildingCurriculumTypeLearnService.GetBuildingCurriculumTypeLearnByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumTypeLearnDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumTypeLearnDTO>>(await _buildingCurriculumTypeLearnService.GetBuildingCurriculumTypeLearn());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumTypeLearnDTO>> Add([FromBody] BuildingCurriculumTypeLearnDTO buildingCurriculumTypeLearnDTO)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumTypeLearnDTO>(await _buildingCurriculumTypeLearnService.AddBuildingCurriculumTypeLearn(_mapper.Map<APP_BuildingCurriculumTypeLearn>(buildingCurriculumTypeLearnDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}

