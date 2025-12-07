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
    public class BuildingCurriculumDayService
    {
   
        private readonly BaseRepository<APP_BuildingCurriculumDay> _buildingCurriculumDay;

        public BuildingCurriculumDayService(BaseRepository<APP_BuildingCurriculumDay> buildingCurriculumDay)
        {
            _buildingCurriculumDay = buildingCurriculumDay;
        }
        public async Task<APP_BuildingCurriculumDay> AddBuildingCurriculumDay(APP_BuildingCurriculumDay aPP_BuildingCurriculumDay)
        {
            EntityEntry<APP_BuildingCurriculumDay> result = _buildingCurriculumDay.Add(aPP_BuildingCurriculumDay);
            await _buildingCurriculumDay.SaveChangesAsync();
            return result.Entity;
        }
		public async Task<List<APP_BuildingCurriculumDay>> AddBuildingCurriculumDayList(List<APP_BuildingCurriculumDay> aPP_BuildingCurriculumDay)
		{
			List<APP_BuildingCurriculumDay> result = _buildingCurriculumDay.AddOrUpdateList(aPP_BuildingCurriculumDay);
			await _buildingCurriculumDay.SaveChangesAsync();
            return result;
		}
      
        public async Task<APP_BuildingCurriculumDay> GetBuildingCurriculumDayByID(int buildingCurriculumID)
        {
            var result= await _buildingCurriculumDay.Items.Include(d=>d.T_Days).FirstOrDefaultAsync(b=>b.BuildingCurriculumID==buildingCurriculumID);
            return result;
        }

        public async Task<List<APP_BuildingCurriculumDay>> GetBuildingCurriculumDay()
        {
            var result = await _buildingCurriculumDay.Items.Include(d => d.T_Days).ToListAsync();
            return result;
        }

        public async Task<List<APP_BuildingCurriculumDay>> GetDayByBuildingCurriculumId(int buildingCurriculumId)
        {
            var result= await _buildingCurriculumDay.Items.Include(d=>d.T_Days).Where(d => d.BuildingCurriculumID == buildingCurriculumId).ToListAsync();
            return result;
        }

    }
}


