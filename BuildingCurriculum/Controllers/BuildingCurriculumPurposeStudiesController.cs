using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BuildingCurriculum.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BuildingCurriculumPurposeStudiesController : ControllerBase
	{
		private readonly BuildingCurriculumPurposeStudiesService _buildingCurriculumPurposeStudiesService;
		private readonly IMapper _mapper;
		private readonly ILogger<BuildingCurriculumPurposeStudiesController> _logger;


		public BuildingCurriculumPurposeStudiesController(BuildingCurriculumPurposeStudiesService buildingCurriculumPurposeStudiesService, IMapper mapper, ILogger<BuildingCurriculumPurposeStudiesController> logger)
		{
			_logger = logger;
			_buildingCurriculumPurposeStudiesService = buildingCurriculumPurposeStudiesService;
			_mapper = mapper;
		}
		// GET: api/<BuildingCurriculumPurposeStudiesController>
		[HttpGet]
		public IEnumerable<string> Get()
		{
			return new string[] { "value1", "value2" };
		}

		// GET api/<BuildingCurriculumPurposeStudiesController>/5
		[HttpGet("{id}")]
		public string Get(int id)
		{
			return "value";
		}

		// POST api/<BuildingCurriculumPurposeStudiesController>
		[HttpPost]
		public async Task<ActionResult<BuildingCurriculumPurposeStudiesDTO>> Add([FromBody] BuildingCurriculumPurposeStudiesDTO buildingCurriculumPurposeStudiesDTO)
		{
			try
			{
				return _mapper.Map<BuildingCurriculumPurposeStudiesDTO>(await _buildingCurriculumPurposeStudiesService.AddBuildingCurriculumPurposeStudies(_mapper.Map<APP_BuildingCurriculumPurposeStudies>(buildingCurriculumPurposeStudiesDTO)));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		// PUT api/<BuildingCurriculumPurposeStudiesController>/5
		[HttpPut("{id}")]
		public void Put(int id, [FromBody] string value)
		{
		}

		// DELETE api/<BuildingCurriculumPurposeStudiesController>/5
		[HttpDelete("{id}")]
		public void Delete(int id)
		{
		}
	}
}
