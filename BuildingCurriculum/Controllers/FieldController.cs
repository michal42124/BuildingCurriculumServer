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
    public class FieldController : ControllerBase
    {
        private readonly FieldService _fieldService;
        private readonly IMapper _mapper;
        private readonly ILogger<FieldController> _logger;






        public FieldController(FieldService fieldService, IMapper mapper, ILogger<FieldController> logger)
        {
            _logger = logger;
            _fieldService = fieldService;
            _mapper = mapper;
        }




        [HttpGet("{id}")]
        public async Task<ActionResult<FieldDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<FieldDTO>(await _fieldService.GetFieldByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }




        [HttpGet]
        public async Task<ActionResult<List<FieldDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<FieldDTO>>(await _fieldService.GetField());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }




        [HttpPost]
        public async Task<ActionResult<FieldDTO>> Add([FromBody] FieldDTO fieldDTO)
        {
            try
            {
                return _mapper.Map<FieldDTO>(await _fieldService.AddField(_mapper.Map<T_Field>(fieldDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
