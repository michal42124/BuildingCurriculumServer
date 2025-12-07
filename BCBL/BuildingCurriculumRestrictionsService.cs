using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class BuildingCurriculumRestrictionsService
    {
        private readonly BaseRepository<APP_BuildingCurriculumRestrictions> _buildingCurriculumRestrictions;

        public BuildingCurriculumRestrictionsService(BaseRepository<APP_BuildingCurriculumRestrictions> buildingCurriculumRestrictions)
        {
            _buildingCurriculumRestrictions = buildingCurriculumRestrictions;
        }
        public async Task<APP_BuildingCurriculumRestrictions> AddBuildingCurriculumRestrictions(APP_BuildingCurriculumRestrictions aPP_BuildingCurriculumRestrictions)
        {
            EntityEntry<APP_BuildingCurriculumRestrictions> result = _buildingCurriculumRestrictions.Add(aPP_BuildingCurriculumRestrictions);
            await _buildingCurriculumRestrictions.SaveChangesAsync();
            return result.Entity;
        }
        public async Task<List<APP_BuildingCurriculumRestrictions>> AddBuildingCurriculumRestrictions(List<APP_BuildingCurriculumRestrictions> ArrAPP_BuildingCurriculumRestrictions)
        {
            List<APP_BuildingCurriculumRestrictions> result = _buildingCurriculumRestrictions.AddOrUpdateList(ArrAPP_BuildingCurriculumRestrictions);
            await _buildingCurriculumRestrictions.SaveChangesAsync();
            return result;
        }
        public async Task<APP_BuildingCurriculumRestrictions> GetBuildingCurriculumRestrictionsByID(int buildingCurriculumRestrictionsID)
        {
            return await _buildingCurriculumRestrictions.Items.FindAsync(buildingCurriculumRestrictionsID);
        }

        public async Task<List<APP_BuildingCurriculumRestrictions>> GetBuildingCurriculumRestrictions()
        {
            var result = await _buildingCurriculumRestrictions.Items.ToListAsync();
            return result.ToList();
        }

        public async Task<APP_BuildingCurriculumRestrictions> GetBuildingCurriculumByID(int buildingCurriculumID)
        {
            return await _buildingCurriculumRestrictions.Items.FirstOrDefaultAsync(x => x.BuildingCurriculumID == buildingCurriculumID);
        }
    }
}
