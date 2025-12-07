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
    public class BuildingCurriculumContentsController : ControllerBase
    {
        private readonly BuildingCurriculumContentsService _buildingCurriculumContentsService;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingCurriculumContentsController> _logger;


        public BuildingCurriculumContentsController(BuildingCurriculumContentsService buildingCurriculumContentsService, IMapper mapper, ILogger<BuildingCurriculumContentsController> logger)
        {
            _logger = logger;
            _buildingCurriculumContentsService = buildingCurriculumContentsService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingCurriculumContentsDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumContentsDTO>(await _buildingCurriculumContentsService.GetBuildingCurriculumContentsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumContentsDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumContentsDTO>>(await _buildingCurriculumContentsService.GetBuildingCurriculumContents());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumContentsDTO>> Add([FromBody] BuildingCurriculumContentsDTO buildingCurriculumContentsDTO)
        {
            try
            {
                return _mapper.Map<BuildingCurriculumContentsDTO>(await _buildingCurriculumContentsService.AddBuildingCurriculumContents(_mapper.Map<APP_BuildingCurriculumContents>(buildingCurriculumContentsDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
