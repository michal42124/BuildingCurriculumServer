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
    public class TypesOfTimeController : ControllerBase
    {
        private readonly TypesOfTimeService _typesOfTimeService;
        private readonly IMapper _mapper;
        private readonly ILogger<TypesOfTimeController> _logger;

        public TypesOfTimeController(TypesOfTimeService typesOfTimeService, IMapper mapper, ILogger<TypesOfTimeController> logger)
        {
            _logger = logger;
            _typesOfTimeService = typesOfTimeService;
            _mapper = mapper;
        }

        [HttpGet("GetByID/{id}")]
        public async Task<ActionResult<TypesOfTimeDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<TypesOfTimeDTO>(await _typesOfTimeService.GetTypesOfTimeByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<TypesOfTimeDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<TypesOfTimeDTO>>(await _typesOfTimeService.GetTypesOfTime());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<TypesOfTimeDTO>> Add([FromBody] TypesOfTimeDTO typesOfTimeDTO)
        {
            try
            {
                return _mapper.Map<TypesOfTimeDTO>(await _typesOfTimeService.AddTypesOfTime(_mapper.Map<APP_TypesOfTime>(typesOfTimeDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TypesOfTimeDTO>> Put(int id, TypesOfTimeDTO typesOfTimeDTO)
        {
            try
            {
                var time = await _typesOfTimeService.UpdateAsync(id, _mapper.Map<APP_TypesOfTime>(typesOfTimeDTO));
                if (time is null)
                    return NotFound();
                return _mapper.Map<TypesOfTimeDTO>(await _typesOfTimeService.GetTypesOfTimeByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<TypesOfTimeDTO>> Delete(int id)
        {
            try
            {
                var time = _typesOfTimeService.DeleteAsync(id);
                if (time is null)
                    return NotFound();
                return _mapper.Map<TypesOfTimeDTO>(await _typesOfTimeService.GetTypesOfTimeByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    
    
}
}
