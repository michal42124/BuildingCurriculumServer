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
    public class SendMailController : ControllerBase
    {

        private readonly TemplateService _templateService;
        private readonly IMapper _mapper;
        private readonly ILogger<SendMailController> _logger;


        public SendMailController(TemplateService templateService, IMapper mapper, ILogger<SendMailController> logger)
        {
            _logger = logger;
            _templateService = templateService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TemplateDTO>> Get(int id)
        {
            try
            {
                return _mapper.Map<TemplateDTO>(await _templateService.GetTemplateByID(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }


        [HttpPost]
        public async Task<ActionResult<TemplateDTO>> Add([FromBody] TemplateDTO templateDTO)
        {
            try
            {
                return _mapper.Map<TemplateDTO>(await _templateService.AddTemplate(_mapper.Map<APP_Template>(templateDTO)));
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }

    }
}
