using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsTypeController : ControllerBase
    {
        private readonly EventsTypeService _eventsTypeService;
        private readonly IMapper _mapper;
        private readonly ILogger<MainController> _logger;

        public EventsTypeController(EventsTypeService eventsTypeService, IMapper mapper, ILogger<MainController> logger) {
            _eventsTypeService = eventsTypeService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<EventsTypeDTO>>> GetEventsType()
        {
            try
            {
                return _mapper.Map<List<EventsTypeDTO>>(await _eventsTypeService.GetEventsType());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
