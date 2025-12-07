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
    public class BuildingCurriculumTypeLearnService
    {
        private readonly BaseRepository<APP_BuildingCurriculumTypeLearn> _buildingCurriculumTypeLearn;

        public BuildingCurriculumTypeLearnService(BaseRepository<APP_BuildingCurriculumTypeLearn> buildingCurriculumTypeLearn)
        {
            _buildingCurriculumTypeLearn = buildingCurriculumTypeLearn;
        }
        public async Task<APP_BuildingCurriculumTypeLearn> AddBuildingCurriculumTypeLearn(APP_BuildingCurriculumTypeLearn aPP_BuildingCurriculumTypeLearn)
        {
            EntityEntry<APP_BuildingCurriculumTypeLearn> result = _buildingCurriculumTypeLearn.Add(aPP_BuildingCurriculumTypeLearn);
            await _buildingCurriculumTypeLearn.SaveChangesAsync();
            return result.Entity;
        }
        public async Task<List<APP_BuildingCurriculumTypeLearn>> AddBuildingCurriculumTypeLearnList(List<APP_BuildingCurriculumTypeLearn> aPP_BuildingCurriculumTypeLearn)
        {
            List<APP_BuildingCurriculumTypeLearn> result = _buildingCurriculumTypeLearn.AddOrUpdateList(aPP_BuildingCurriculumTypeLearn);
            await _buildingCurriculumTypeLearn.SaveChangesAsync();
            return result;
        }

        public async Task<APP_BuildingCurriculumTypeLearn> GetBuildingCurriculumTypeLearnByID(int buildingCurriculumID)
        {
            return await _buildingCurriculumTypeLearn.Items.FindAsync(buildingCurriculumID);
        }

        public async Task<List<APP_BuildingCurriculumTypeLearn>> GetBuildingCurriculumTypeLearn()
        {
            return  await _buildingCurriculumTypeLearn.Items.ToListAsync();
             
        }


    }
}

