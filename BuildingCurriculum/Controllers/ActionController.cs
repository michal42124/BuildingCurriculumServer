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
    public class ActionController : ControllerBase
    {
        private readonly ActionService _actionService;
        private readonly IMapper _mapper;
        private readonly ILogger<ActionController> _logger;

        public ActionController(ActionService actionService, IMapper mapper, ILogger<ActionController> logger)
        {
            _actionService = actionService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<ActionDTO>>> GetActionsBySchoolId(int schoolId)
        {
            try
            {
               return _mapper.Map<List<ActionDTO>>(await _actionService.GetActionsBySchoolId(schoolId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
        [HttpPut]
        public async Task<ActionResult<string?>> SendEmail(int actionID, List<APP_UserPerSchool> listUsers)
        {
            APP_Action a=await _actionService.GetActionById(actionID);
           return Ok(_actionService.SendEmail(_mapper.Map<APP_Action>(a), listUsers));
        }

        [HttpPost]
        public async Task<ActionResult<ActionDTO>> AddAction(ActionDTO action)
        {
            try
            {
                return Ok(_mapper.Map<ActionDTO>(await _actionService.AddAction(_mapper.Map<APP_Action>(action))));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

    }
}
