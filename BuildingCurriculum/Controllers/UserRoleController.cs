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
    public class UserRoleController : ControllerBase
    {
        private readonly UserRoleService _userRoleService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserRoleController> _logger;

        public UserRoleController(UserRoleService userRoleService, IMapper mapper, ILogger<UserRoleController> logger)
        {
            _logger = logger;
            _userRoleService = userRoleService;
            _mapper = mapper;
        }

        [HttpGet("GetByID/{id}")]
        public async Task<ActionResult<UserRoleDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<UserRoleDTO>(await _userRoleService.GetUserRoleByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<UserRoleDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<UserRoleDTO>>(await _userRoleService.GetUserRole());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserRoleDTO>> Add([FromBody] UserRoleDTO userRoleDTO)
        {
            try
            {
                return _mapper.Map<UserRoleDTO>(await _userRoleService.AddUserRole(_mapper.Map<SEC_UserRole>(userRoleDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserRoleDTO>> Put(int id, UserRoleDTO userRoleDTO)
        {
            try
            {
                var time = await _userRoleService.UpdateAsync(id, _mapper.Map<SEC_UserRole>(userRoleDTO));
                if (time is null)
                    return NotFound();
                return _mapper.Map<UserRoleDTO>(await _userRoleService.GetUserRoleByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<UserRoleDTO>> Delete(int id)
        {
            try
            {
                var time = _userRoleService.DeleteAsync(id);
                if (time is null)
                    return NotFound();
                return _mapper.Map<UserRoleDTO>(await _userRoleService.GetUserRoleByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
