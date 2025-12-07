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
    public class EventsAndVacationsController : ControllerBase
    {
        private readonly EventsAndVacationsService _eventsAndVacationsService;
        private readonly IMapper _mapper;
        private readonly ILogger<EventsAndVacationsController> _logger;

        public EventsAndVacationsController(EventsAndVacationsService eventsAndVacationsService, IMapper mapper, ILogger<EventsAndVacationsController> logger)
        {
            _logger = logger;
            _eventsAndVacationsService = eventsAndVacationsService;
            _mapper = mapper;
        }

        [HttpGet("GetByID/{id}")]
        public async Task<ActionResult<EventsAndVacationsDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<EventsAndVacationsDTO>(await _eventsAndVacationsService.GetEventsAndVacationsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<EventsAndVacationsDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<EventsAndVacationsDTO>>(await _eventsAndVacationsService.GetEventsAndVacations());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<EventsAndVacationsDTO>> Add([FromBody] EventsAndVacationsDTO eventsAndVacationsDTO)
        {
            try
            {
                return _mapper.Map<EventsAndVacationsDTO>(await _eventsAndVacationsService.AddEventsAndVacations(_mapper.Map<APP_EventsAndVacations>(eventsAndVacationsDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EventsAndVacationsDTO>> Put(int id, EventsAndVacationsDTO eventsAndVacationsDTO)
        {
            try
            {
                var time = await _eventsAndVacationsService.UpdateAsync(id, _mapper.Map<APP_EventsAndVacations>(eventsAndVacationsDTO));
                if (time is null)
                    return NotFound();
                return _mapper.Map<EventsAndVacationsDTO>(await _eventsAndVacationsService.GetEventsAndVacationsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<EventsAndVacationsDTO>> Delete(int id)
        {
            try
            {
                var time = _eventsAndVacationsService.DeleteAsync(id);
                if (time is null)
                    return NotFound();
                return _mapper.Map<EventsAndVacationsDTO>(await _eventsAndVacationsService.GetEventsAndVacationsByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpGet("GetEventsAndVacationsBySchoolID/{schoolID}")]
        public async Task<ActionResult<EventsAndVacationsDTO>> GetEventsAndVacationsBySchoolID(int schoolID)
        {
            try
            {
                return _mapper.Map<EventsAndVacationsDTO>(await _eventsAndVacationsService.GetEventsAndVacationsByID(schoolID));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
