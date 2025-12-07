using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurposeStudiesController : ControllerBase
    {

        private readonly PurposeStudiesService _purposeStudiesService;
        private readonly IMapper _mapper;
        private readonly ILogger<MainController> _logger;

        public PurposeStudiesController(PurposeStudiesService purposeStudiesService, IMapper mapper, ILogger<MainController> logger)
        {
            _purposeStudiesService = purposeStudiesService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<PurposeStudiesDTO>>> GetPurposeStudies()
        {
            try
            {
                return _mapper.Map<List<PurposeStudiesDTO>>(await _purposeStudiesService.GetPurposeStudies());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
