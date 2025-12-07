using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class BuildingCurriculumPurposeStudiesService
	{
		private readonly BaseRepository<APP_BuildingCurriculumPurposeStudies> _buildingCurriculumPurposeStudies;

		public BuildingCurriculumPurposeStudiesService(BaseRepository<APP_BuildingCurriculumPurposeStudies> buildingCurriculumPurposeStudies)
		{
			_buildingCurriculumPurposeStudies = buildingCurriculumPurposeStudies;
		}
		public async Task<APP_BuildingCurriculumPurposeStudies> AddBuildingCurriculumPurposeStudies(APP_BuildingCurriculumPurposeStudies aPP_BuildingCurriculumPurposeStudies)
		{
			EntityEntry<APP_BuildingCurriculumPurposeStudies> result = _buildingCurriculumPurposeStudies.Add(aPP_BuildingCurriculumPurposeStudies);
			await _buildingCurriculumPurposeStudies.SaveChangesAsync();
			return result.Entity;
		}
        public async Task<List<APP_BuildingCurriculumPurposeStudies>> AddBuildingCurriculumPurposeStudiesList(List<APP_BuildingCurriculumPurposeStudies> aPP_BuildingCurriculumPurposeStudies)
        {
            List<APP_BuildingCurriculumPurposeStudies> result = _buildingCurriculumPurposeStudies.AddOrUpdateList(aPP_BuildingCurriculumPurposeStudies);
            await _buildingCurriculumPurposeStudies.SaveChangesAsync();
            return result;
        }
    }
}
