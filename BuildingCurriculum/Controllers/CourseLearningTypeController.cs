using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{
   

        [Route("api/[Controller]")]
        [ApiController]
        public class CourseLearningTypeController : ControllerBase
        {
            private readonly CourseLearningTypeService _CourseLearningTypeService;
            private readonly IMapper _mapper;
            private readonly ILogger<CourseLearningTypeController> _logger;


            public CourseLearningTypeController(CourseLearningTypeService CourseLearningTypeService, IMapper mapper, ILogger<CourseLearningTypeController> logger)
            {
                _logger = logger;
                _CourseLearningTypeService = CourseLearningTypeService;
                _mapper = mapper;
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<CourseLearningTypeDTO>> Get(int id)
            {
                try
                {
                    return _mapper.Map<CourseLearningTypeDTO>(await _CourseLearningTypeService.GetCourseLearningTypeByID(id));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    return BadRequest();
                }
            }

            [HttpGet]
            public async Task<ActionResult<List<CourseLearningTypeDTO>>> Get()
            {
                try
                {
                    return _mapper.Map<List<CourseLearningTypeDTO>>(await _CourseLearningTypeService.GetCourseLearningType());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    return BadRequest();
                }
            }

            [HttpPost]
            public async Task<ActionResult<CourseLearningTypeDTO>> Add([FromBody] CourseLearningTypeDTO courseLearningTypeDTO)
            {
                try
                {
                    return _mapper.Map<CourseLearningTypeDTO>(await _CourseLearningTypeService.AddCourseLearningType(_mapper.Map<APP_CourseLearningType>(courseLearningTypeDTO)));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    return BadRequest();
                }



            }
        }





   
}
