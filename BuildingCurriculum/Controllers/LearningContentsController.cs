using AutoMapper;
using BCBL;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LearningContentsController : ControllerBase
    {

        private readonly LearningContentsService _learningContentsService;
        private readonly IMapper _mapper;
        private readonly ILogger<MainController> _logger;

        public LearningContentsController(LearningContentsService learningContentsService, IMapper mapper, ILogger<MainController> logger)
        {
            _learningContentsService = learningContentsService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<LearningContentsDTO>>> GetLearningContents()
        {
            try
            {
                return _mapper.Map<List<LearningContentsDTO>>(await _learningContentsService.GetLearningContents());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest();
            }
        }
    }
}
