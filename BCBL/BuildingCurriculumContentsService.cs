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
    public class BuildingCurriculumContentsService
    {
        private readonly BaseRepository<APP_BuildingCurriculumContents> _buildingCurriculumContents;

        public BuildingCurriculumContentsService(BaseRepository<APP_BuildingCurriculumContents> buildingCurriculumContents)
        {
            _buildingCurriculumContents = buildingCurriculumContents;
        }
        public async Task<APP_BuildingCurriculumContents> AddBuildingCurriculumContents(APP_BuildingCurriculumContents aPP_BuildingCurriculumContents)
        {
            EntityEntry<APP_BuildingCurriculumContents> result = _buildingCurriculumContents.Add(aPP_BuildingCurriculumContents);
            await _buildingCurriculumContents.SaveChangesAsync();
            return result.Entity;
        }
		public async Task<List<APP_BuildingCurriculumContents>> AddBuildingCurriculumContentsList(List<APP_BuildingCurriculumContents> aPP_BuildingCurriculumContents)
		{
			List<APP_BuildingCurriculumContents> result = _buildingCurriculumContents.AddOrUpdateList(aPP_BuildingCurriculumContents);
			await _buildingCurriculumContents.SaveChangesAsync();
			return result;
		}

		public async Task<APP_BuildingCurriculumContents> GetBuildingCurriculumContentsByID(int buildingCurriculumID)
        {
            return await _buildingCurriculumContents.Items.FindAsync(buildingCurriculumID);
        }

        public async Task<List<APP_BuildingCurriculumContents>> GetBuildingCurriculumContents()
        {
            var result = await _buildingCurriculumContents.Items.ToListAsync();
            return result;
        }
    }
}
