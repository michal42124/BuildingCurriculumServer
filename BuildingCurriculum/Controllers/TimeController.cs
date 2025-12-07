using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeController : ControllerBase
    {
        private readonly TimeService _timeService;
        private readonly IMapper _mapper;
        private readonly ILogger<TimeController> _logger;

        public TimeController(TimeService timeService, IMapper mapper, ILogger<TimeController> logger)
        {
            _timeService = timeService;
            _mapper = mapper;
            _logger = logger;
        }
        //GET: api/<TimeController>
        [HttpGet]
        public async Task<ActionResult<List<BuildingCurriculumTimeDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumTimeDTO>>(await _timeService.GetAllAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // GET api/<TimeController>/5
        [HttpGet("{id}")]

        public async Task<ActionResult<BuildingCurriculumTimeDTO>> Get(int id)
        {
            try
            {
                var time = await _timeService.GetByIdAsync(id);
                if (time is null)
                    return NotFound();
                return _mapper.Map<BuildingCurriculumTimeDTO>(await _timeService.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // POST api/<TimeController>
        [HttpPost]
        public async Task<ActionResult<BuildingCurriculumTimeDTO>> Post(int id, BuildingCurriculumTimeDTO value)
        {
            try
            {
                var time = await _timeService.AddAsync(_mapper.Map<APP_BuildingCurriculumTime>(value));
                if (time is null)
                    return NotFound();
                return _mapper.Map<BuildingCurriculumTimeDTO>(await _timeService.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // PUT api/<TimeController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<BuildingCurriculumTimeDTO>> Put(int id, BuildingCurriculumTimeDTO value)
        {
            try
            {
                var time = await _timeService.UpdateAsync(id, _mapper.Map<APP_BuildingCurriculumTime>(value));
                if (time is null)
                    return NotFound();
                return _mapper.Map<BuildingCurriculumTimeDTO>(await _timeService.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        // DELETE api/<TimeController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<BuildingCurriculumTimeDTO>> Delete(int id)
        {
            try
            {
                var time = _timeService.DeleteAsync(id);
                if (time is null)
                    return NotFound();
                return _mapper.Map<BuildingCurriculumTimeDTO>(await _timeService.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetTimeByBuildingCurriculumId/{buildingCurriculumId}")]
        public async Task<ActionResult<List<BuildingCurriculumTimeDTO>>> GetTimeByBuildingCurriculumId(int buildingCurriculumId)
        {
            try
            {
                return _mapper.Map<List<BuildingCurriculumTimeDTO>>(await _timeService.GetTimeByBuildingCurriculumId(buildingCurriculumId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
