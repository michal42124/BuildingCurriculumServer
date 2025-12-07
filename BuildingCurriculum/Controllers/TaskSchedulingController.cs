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
    public class TaskSchedulingController : ControllerBase
    {
        private readonly TaskSchedulingService _taskSchedulingService;
        private readonly IMapper _mapper;
        private readonly ILogger<TaskSchedulingController> _logger;

        public TaskSchedulingController(TaskSchedulingService taskSchedulingService, IMapper mapper, ILogger<TaskSchedulingController> logger)
        {
            _logger = logger;
            _taskSchedulingService = taskSchedulingService;
            _mapper = mapper;
        }

        [HttpPost("{actionId}")]
        public async Task<ActionResult<App_ScheduledTask>> AddScheduledTask(int actionId,double date,[FromBody] List<UserPerSchoolDTO> listUsers)
        {
            try
            {
                //התאריך מתקבל כמספר שניות ואז ממירים אותו לתאריך כדי שיהיה אפשר לשלוח בקלות מאנגולר
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                dateTime = dateTime.AddSeconds(date).ToLocalTime();
                return Ok(await _taskSchedulingService.AddScheduledTask(dateTime, actionId, _mapper.Map<List<APP_UserPerSchool>>(listUsers)));
            }
            catch (Exception ex) {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("run")]
        public async Task Run()
        {
            await _taskSchedulingService.Run();
        }

        //[HttpGet("GetByID/{id}")]
        //public async Task<ActionResult<TaskSchedulingDTO>> Get(int id)
        //{
        //    try
        //    {
        //        return _mapper.Map<TaskSchedulingDTO>(await _taskSchedulingService.GetTaskSchedulingByID(id));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest();
        //    }
        //}

        //[HttpGet]
        //public async Task<ActionResult<List<TaskSchedulingDTO>>> Get()
        //{
        //    try
        //    {
        //        return _mapper.Map<List<TaskSchedulingDTO>>(await _taskSchedulingService.GetTaskScheduling());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest();
        //    }
        //}

        //[HttpPost]
        //public async Task<ActionResult<TaskSchedulingDTO>> Add([FromBody] TaskSchedulingDTO taskSchedulingDTO)
        //{
        //    try
        //    {
        //        return _mapper.Map<TaskSchedulingDTO>(await _taskSchedulingService.AddTaskScheduling(_mapper.Map<APP_TaskScheduling>(taskSchedulingDTO)));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest();
        //    }
        //}

        //[HttpPut("{id}")]
        //public async Task<ActionResult<TaskSchedulingDTO>> Put(int id, TaskSchedulingDTO taskSchedulingDTO)
        //{
        //    try
        //    {
        //        var time = await _taskSchedulingService.UpdateAsync(id, _mapper.Map<APP_TaskScheduling>(taskSchedulingDTO));
        //        if (time is null)
        //            return NotFound();
        //        return _mapper.Map<TaskSchedulingDTO>(await _taskSchedulingService.GetTaskSchedulingByID(id));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest();
        //    }
        //}

        //[HttpDelete("{id}")]
        //public async Task<ActionResult<TaskSchedulingDTO>> Delete(int id)
        //{
        //    try
        //    {
        //        var time = _taskSchedulingService.DeleteAsync(id);
        //        if (time is null)
        //            return NotFound();
        //        return _mapper.Map<TaskSchedulingDTO>(await _taskSchedulingService.GetTaskSchedulingByID(id));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest();
        //    }
        //}
        //[HttpGet("GetEventsAndVacationsBySchoolID/{schoolID}")]
        //public async Task<ActionResult<TaskSchedulingDTO>> GetEventsAndVacationsBySchoolID(int schoolID)
        //{
        //    try
        //    {
        //        return _mapper.Map<TaskSchedulingDTO>(await _taskSchedulingService.GetTaskSchedulingByID(schoolID));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest();
        //    }
        //}
    }
}
