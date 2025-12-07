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
    public class BuildingCurriculumRestrictionsController : ControllerBase
    {
        private readonly BuildingCurriculumRestrictionsService _buildingCurriculumRestrictionsService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumRestrictionsController> _logger;


        public BuildingCurriculumRestrictionsController(BuildingCurriculumRestrictionsService buildingCurriculumRestrictionsService, IMapper mapper, ILogger<BuildingCurriculumRestrictionsController> logger)
        {
            _logger = logger;
            _buildingCurriculumRestrictionsService = buildingCurriculumRestrictionsService;
            _mapper = mapper;
        }

        [HttpGet("GetByID/{id}")]
        public async Task<ActionResult<BuildingCurriculumRestrictionsDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumRestrictionsDTO>(await _buildingCurriculumRestrictionsService.GetBuildingCurriculumRestrictionsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumRestrictionsDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumRestrictionsDTO>>(await _buildingCurriculumRestrictionsService.GetBuildingCurriculumRestrictions());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumRestrictionsDTO>> Add([FromBody] BuildingCurriculumRestrictionsDTO buildingCurriculumRestrictionsDTO)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumRestrictionsDTO>(await _buildingCurriculumRestrictionsService.AddBuildingCurriculumRestrictions(_mapper.Map<APP_BuildingCurriculumRestrictions>(buildingCurriculumRestrictionsDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpPost("List")]
        public async Task<ActionResult<List<BuildingCurriculumRestrictionsDTO>>> Add([FromBody] List<BuildingCurriculumRestrictionsDTO> arrBuildingCurriculumRestrictionsDTO)
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumRestrictionsDTO>>(await _buildingCurriculumRestrictionsService.AddBuildingCurriculumRestrictions(_mapper.Map<List<APP_BuildingCurriculumRestrictions>>(arrBuildingCurriculumRestrictionsDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet("GetBuildingCurriculumID/{buildingCurriculumID}")]
        public async Task<ActionResult<BuildingCurriculumRestrictionsDTO>> GetBuildingCurriculumID(int buildingCurriculumID)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumRestrictionsDTO>(await _buildingCurriculumRestrictionsService.GetBuildingCurriculumByID(buildingCurriculumID));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
