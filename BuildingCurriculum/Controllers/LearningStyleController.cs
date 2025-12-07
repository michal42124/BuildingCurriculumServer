using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LearningStyleController : ControllerBase
    {
        private readonly LearningStyleService _learningStyleService;
        private readonly IMapper _mapper;
        private readonly ILogger<MainController> _logger;

        public LearningStyleController(LearningStyleService learningStyleService, IMapper mapper, ILogger<MainController> logger)
        {
            _learningStyleService = learningStyleService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<LearningStyleDTO>>> GetLearningStyle()
        {
            try
            {
                return _mapper.Map<List<LearningStyleDTO>>(await _learningStyleService.GetLearningStyle());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
