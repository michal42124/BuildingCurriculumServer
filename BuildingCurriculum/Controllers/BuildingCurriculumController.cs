using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BuildingCurriculum.Controllers
{
	[Route("api/[Controller]")]
	[ApiController]
	public class BuildingCurriculumController : ControllerBase
	{
		private readonly BuildingCurriculumService _buildingCurriculumService;
		private readonly BuildingCurriculumDayService _buildingCurriculumDayService;
		private readonly BuildingCurriculumContentsService _buildingCurriculumContentsService;
		private readonly TimeService _timeService;
		private readonly BuildingCurriculumPurposeStudiesService _buildingCurriculumPurposeStudiesService;
		private readonly BuildingCurriculumTypeLearnService _buildingCurriculumTypeLearnService;


		private readonly IMapper _mapper;
		private readonly ILogger<BuildingCurriculumController> _logger;


		public BuildingCurriculumController(BuildingCurriculumService buildingCurriculumService, IMapper mapper, ILogger<BuildingCurriculumController> logger, BuildingCurriculumDayService buildingCurriculumDayService, TimeService timeService, BuildingCurriculumContentsService buildingCurriculumContentsService, BuildingCurriculumPurposeStudiesService buildingCurriculumPurposeStudiesService, BuildingCurriculumTypeLearnService buildingCurriculumTypeLearnService)
		{
			_logger = logger;
			_buildingCurriculumService = buildingCurriculumService;
			_buildingCurriculumDayService = buildingCurriculumDayService;
			_timeService = timeService;
			_buildingCurriculumContentsService = buildingCurriculumContentsService;
			_buildingCurriculumPurposeStudiesService = buildingCurriculumPurposeStudiesService;
			_buildingCurriculumTypeLearnService = buildingCurriculumTypeLearnService;
			_mapper = mapper;
		}

		[HttpPost]
		public async Task<ActionResult<BuildingCurriculumDTO>> Add([FromBody] BuildingCurriculumDTO buildingCurriculumDTO)
		{

			try
			{
				List<BuildingCurriculumDayDTO> aPP_BuildingCurriculumDay=new List<BuildingCurriculumDayDTO>() ;
				List<BuildingCurriculumTimeDTO> aPP_BuildingCurriculumTime= new List<BuildingCurriculumTimeDTO>();
				List<BuildingCurriculumContentsDTO> aPP_BuildingCurriculumContents = new List<BuildingCurriculumContentsDTO>();
				List<BuildingCurriculumPurposeStudiesDTO> aPP_BuildingCurriculumPurposeStudies = new List<BuildingCurriculumPurposeStudiesDTO>();
				List<BuildingCurriculumTypeLearnDTO> aPP_BuildingCurriculumTypeLearn = new List<BuildingCurriculumTypeLearnDTO>();



				BuildingCurriculumDTO result = _mapper.Map<BuildingCurriculumDTO>(_buildingCurriculumService.AddBuildingCurriculum(_mapper.Map<APP_BuildingCurriculum>(buildingCurriculumDTO)).Result);


				if (buildingCurriculumDTO.APP_BuildingCurriculumDays != null)
				{
					buildingCurriculumDTO.APP_BuildingCurriculumDays.ForEach(b => b.BuildingCurriculumID = result.BuildingCurriculumID);
					aPP_BuildingCurriculumDay = _mapper.Map<List<BuildingCurriculumDayDTO>>(_buildingCurriculumDayService.AddBuildingCurriculumDayList(_mapper.Map<List<APP_BuildingCurriculumDay>>(buildingCurriculumDTO.APP_BuildingCurriculumDays)).Result);
				}

				if (buildingCurriculumDTO.APP_BuildingCurriculumTimes != null)
				{
					buildingCurriculumDTO.APP_BuildingCurriculumTimes.ForEach(b => {
						b.BuildingCurriculumID = result.BuildingCurriculumID;
					});
					aPP_BuildingCurriculumTime = _mapper.Map<List<BuildingCurriculumTimeDTO>>(_timeService.AddBuildingCurriculumTimeList(_mapper.Map<List<APP_BuildingCurriculumTime>>(buildingCurriculumDTO.APP_BuildingCurriculumTimes)).Result);

				}

				if (buildingCurriculumDTO.APP_BuildingCurriculumContents != null)
				{
					buildingCurriculumDTO.APP_BuildingCurriculumContents.ForEach(b => b.BuildingCurriculumID = result.BuildingCurriculumID);
					aPP_BuildingCurriculumContents = _mapper.Map<List<BuildingCurriculumContentsDTO>>(_buildingCurriculumContentsService.AddBuildingCurriculumContentsList(_mapper.Map<List<APP_BuildingCurriculumContents>>(buildingCurriculumDTO.APP_BuildingCurriculumContents)).Result);

				}

				if (buildingCurriculumDTO.APP_BuildingCurriculumPurposeStudies != null)
				{
					buildingCurriculumDTO.APP_BuildingCurriculumPurposeStudies.ForEach(b => b.BuildingCurriculumId = result.BuildingCurriculumID);
					aPP_BuildingCurriculumPurposeStudies = _mapper.Map<List<BuildingCurriculumPurposeStudiesDTO>>(_buildingCurriculumPurposeStudiesService.AddBuildingCurriculumPurposeStudiesList(_mapper.Map<List<APP_BuildingCurriculumPurposeStudies>>(buildingCurriculumDTO.APP_BuildingCurriculumPurposeStudies)).Result);

				}

				if (buildingCurriculumDTO.APP_BuildingCurriculumTypeLearn != null)
				{
					buildingCurriculumDTO.APP_BuildingCurriculumTypeLearn.ForEach(b => b.BuildingCurriculumID = result.BuildingCurriculumID);
					aPP_BuildingCurriculumTypeLearn =_mapper.Map<List<BuildingCurriculumTypeLearnDTO>>(_buildingCurriculumTypeLearnService.AddBuildingCurriculumTypeLearnList(_mapper.Map<List<APP_BuildingCurriculumTypeLearn>>(buildingCurriculumDTO.APP_BuildingCurriculumTypeLearn)).Result);

				}

				if(buildingCurriculumDTO.Location!=null)
				{
					result.Location=buildingCurriculumDTO.Location;
					result.LocationID=buildingCurriculumDTO.LocationID;
				}

				result.APP_BuildingCurriculumDays = aPP_BuildingCurriculumDay;
				result.APP_BuildingCurriculumTimes = aPP_BuildingCurriculumTime;
				result.APP_BuildingCurriculumPurposeStudies = aPP_BuildingCurriculumPurposeStudies;
				result.APP_BuildingCurriculumContents=aPP_BuildingCurriculumContents;
				result.APP_BuildingCurriculumTypeLearn = aPP_BuildingCurriculumTypeLearn;

				return result;

			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<BuildingCurriculumDTO>> Get(int id)
		{
			try
			{
				return _mapper.Map<BuildingCurriculumDTO>(await _buildingCurriculumService.GetBuildingCurriculumByID(id));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}

		[HttpGet]
		public async Task<ActionResult<List<BuildingCurriculumDTO>>> Get()
		{
			try
			{
				return _mapper.Map<List<BuildingCurriculumDTO>>(await _buildingCurriculumService.GetBuildingCurriculum());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				return BadRequest();
			}
		}
	}
}
