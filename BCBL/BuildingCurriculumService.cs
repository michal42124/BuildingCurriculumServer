using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class BuildingCurriculumService
	{
		private readonly BaseRepository<APP_BuildingCurriculum> _buildingCurriculum;
		private readonly BuildingCurriculumDayService _buildingCurriculumDayService;
		private readonly BuildingCurriculumContentsService _buildingCurriculumContentsService;
		private readonly TimeService _timeService;
		private readonly BuildingCurriculumPurposeStudiesService _buildingCurriculumPurposeStudiesService;
		private readonly BuildingCurriculumTypeLearnService _buildingCurriculumTypeLearnService;




		public BuildingCurriculumService(BaseRepository<APP_BuildingCurriculum> buildingCurriculum, BuildingCurriculumDayService buildingCurriculumDayService, TimeService timeService, BuildingCurriculumContentsService buildingCurriculumContentsService, BuildingCurriculumPurposeStudiesService buildingCurriculumPurposeStudiesService, BuildingCurriculumTypeLearnService buildingCurriculumTypeLearnService)
		{
			_buildingCurriculum = buildingCurriculum;
			_buildingCurriculumDayService = buildingCurriculumDayService;
			_timeService = timeService;
			_buildingCurriculumContentsService = buildingCurriculumContentsService;
			_buildingCurriculumPurposeStudiesService = buildingCurriculumPurposeStudiesService;
			_buildingCurriculumTypeLearnService = buildingCurriculumTypeLearnService;

		}


		public async Task<APP_BuildingCurriculum> GetBuildingCurriculumByID(int buildingCurriculumID)
		{
			return await _buildingCurriculum.Items.FindAsync(buildingCurriculumID);
		}

		public async Task<List<APP_BuildingCurriculum>> GetBuildingCurriculum()
		{
			return await _buildingCurriculum.Items.ToListAsync();
		}


		public async Task<APP_BuildingCurriculum> AddBuildingCurriculum(APP_BuildingCurriculum aPP_BuildingCurriculum)
		{
			APP_BuildingCurriculum result = _buildingCurriculum.Add(aPP_BuildingCurriculum).Entity;
			await _buildingCurriculum.SaveChangesAsync();
			return result;
			/////פה להוסיף את החלוקה של האביקט...
		}
	}
}
