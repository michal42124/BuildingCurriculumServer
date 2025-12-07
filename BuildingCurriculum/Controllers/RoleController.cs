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
    public class RoleController : ControllerBase
    {
        private readonly RoleService _roleService;
        private readonly IMapper _mapper;
        private readonly ILogger<RoleController> _logger;

        public RoleController(RoleService roleService, IMapper mapper, ILogger<RoleController> logger)
        {
            _logger = logger;
            _roleService = roleService;
            _mapper = mapper;
        }

        [HttpGet("GetByID/{id}")]
        public async Task<ActionResult<RoleDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<RoleDTO>(await _roleService.GetRoleByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<RoleDTO>>> Get()
        {
            try
            {
                return _mapper.Map<List<RoleDTO>>(await _roleService.GetRole());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<RoleDTO>> Add([FromBody] RoleDTO roleDTO)
        {
            try
            {
                return _mapper.Map<RoleDTO>(await _roleService.AddRole(_mapper.Map<SEC_Role>(roleDTO)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RoleDTO>> Put(int id, RoleDTO roleDTO)
        {
            try
            {
                var time = await _roleService.UpdateAsync(id, _mapper.Map<SEC_Role>(roleDTO));
                if (time is null)
                    return NotFound();
                return _mapper.Map<RoleDTO>(await _roleService.GetRoleByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<RoleDTO>> Delete(int id)
        {
            try
            {
                var time = _roleService.DeleteAsync(id);
                if (time is null)
                    return NotFound();
                return _mapper.Map<RoleDTO>(await _roleService.GetRoleByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
