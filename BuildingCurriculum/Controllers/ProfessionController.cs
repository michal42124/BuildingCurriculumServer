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
    public class ProfessionController : ControllerBase
    {
        private readonly ProfessionService _professionService;
        private readonly IMapper _mapper;
        private readonly ILogger<ProfessionController> _logger;
        public ProfessionController(ProfessionService professionService, IMapper mapper, ILogger<ProfessionController> logger)
        {
            _professionService = professionService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProfessionDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<ProfessionDTO>(await _professionService.GetProfessionByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<ProfessionDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<ProfessionDTO>>(await _professionService.GetProfession());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<ProfessionDTO>> Add([FromBody] ProfessionDTO professionDTO)
        {
            try
            {
                return _mapper.Map<ProfessionDTO>(await _professionService.AddProfession(_mapper.Map<APP_Profession>(professionDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
