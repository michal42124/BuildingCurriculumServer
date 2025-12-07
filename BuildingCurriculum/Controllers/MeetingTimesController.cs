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
    public class MeetingTimesController : ControllerBase
    {
        private readonly MeetingTimesService _meetingTimesService;
        private readonly IMapper _mapper;
        private readonly ILogger<MeetingTimesController> _logger;

        public MeetingTimesController(MeetingTimesService meetingTimesService, IMapper mapper, ILogger<MeetingTimesController> logger)
        {
            _logger = logger;
            _meetingTimesService = meetingTimesService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MeetingTimesDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<MeetingTimesDTO>(await _meetingTimesService.GetMeetingTimesByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<MeetingTimesDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<MeetingTimesDTO>>(await _meetingTimesService.GetMeetingTimes());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<MeetingTimesDTO>> Add([FromBody] MeetingTimesDTO meetingTimesDTO)
        {
            try
            {
                return _mapper.Map<MeetingTimesDTO>(await _meetingTimesService.AddMeetingTimes(_mapper.Map<APP_MeetingTimes>(meetingTimesDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
