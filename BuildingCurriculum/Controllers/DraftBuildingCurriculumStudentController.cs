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
    public class DraftBuildingCurriculumStudentController : ControllerBase
    {
        private readonly DraftBuildingCurriculumStudentService _draftBuildingCurriculumStudentService;
        private readonly IMapper _mapper;
        private readonly ILogger<DraftBuildingCurriculumStudentController> _logger;


        public DraftBuildingCurriculumStudentController(DraftBuildingCurriculumStudentService draftBuildingCurriculumStudentService, IMapper mapper, ILogger<DraftBuildingCurriculumStudentController> logger)
        {
            _logger = logger;
            _draftBuildingCurriculumStudentService = draftBuildingCurriculumStudentService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DraftBuildingCurriculumStudentDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<DraftBuildingCurriculumStudentDTO>(await _draftBuildingCurriculumStudentService.GetDraftBuildingCurriculumStudentByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<DraftBuildingCurriculumStudentDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<DraftBuildingCurriculumStudentDTO>>(await _draftBuildingCurriculumStudentService.GetDraftBuildingCurriculumStudent());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<DraftBuildingCurriculumStudentDTO>> Add([FromBody] DraftBuildingCurriculumStudentDTO draftBuildingCurriculumStudentDTO)
        {
            try
            {
                return _mapper.Map<DraftBuildingCurriculumStudentDTO>(await _draftBuildingCurriculumStudentService.AddDraftBuildingCurriculumStudent(_mapper.Map<APP_DraftBuildingCurriculumStudent>(draftBuildingCurriculumStudentDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
