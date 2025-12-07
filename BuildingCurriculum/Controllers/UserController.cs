using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public UserService _userService { get; set; }
        private readonly IMapper _mapper;
        private readonly ILogger<UserController> _logger;

        public UserController(UserService userService, IMapper mapper, ILogger<UserController> logger) {
            _userService = userService;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserPerSchoolDTO>>> GetAllUsersBySchoolId(int schoolId)
        {
            return Ok(_mapper.Map<List<UserPerSchoolDTO>>(await _userService.GetAllUsersBySchoolId(schoolId)));
        }
    }
}
