using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.Extensions.Logging;

namespace BCBL
{
    public class TimeService
    {
        private readonly BaseRepository<APP_BuildingCurriculumTime> _buildingCurriculumTime;

        public TimeService(BaseRepository<APP_BuildingCurriculumTime> buildingCurriculumTime)
        {
            _buildingCurriculumTime = buildingCurriculumTime;
        }
        public TimeService()
        {

        }

        public async Task<APP_BuildingCurriculumTime> AddAsync(APP_BuildingCurriculumTime entity)
        {
            
                EntityEntry<APP_BuildingCurriculumTime> result = _buildingCurriculumTime.AddOrUpdate(entity);
                await _buildingCurriculumTime.SaveChangesAsync();
                return result.Entity;
    
        }

		public async Task<List<APP_BuildingCurriculumTime>> AddBuildingCurriculumTimeList(List<APP_BuildingCurriculumTime> aPP_BuildingCurriculumTimes)
		{
			List<APP_BuildingCurriculumTime> result = _buildingCurriculumTime.AddOrUpdateList(aPP_BuildingCurriculumTimes);
			await _buildingCurriculumTime.SaveChangesAsync();
			return result;
		}


		public async Task DeleteAsync(int id)
        {
         
                _buildingCurriculumTime.RemoveById(id);
                await _buildingCurriculumTime.SaveChangesAsync();
       
        }

        public async Task<List<APP_BuildingCurriculumTime>> GetAllAsync()
        {
                var result = await _buildingCurriculumTime.Items.ToListAsync();
                return result;

        }
        
        public async Task<APP_BuildingCurriculumTime?> GetByIdAsync(int BuildingCurriculumID)
        {
            
                return await _buildingCurriculumTime.Items.FindAsync(BuildingCurriculumID);

        }
        public async Task<APP_BuildingCurriculumTime> UpdateAsync(int id, APP_BuildingCurriculumTime entity)
        {
            
                entity.BuildingCurriculumID = id;
                var saveTime = _buildingCurriculumTime.Update(entity);
                await _buildingCurriculumTime.SaveChangesAsync();
                return saveTime.Entity;
        }


        public async Task<List<APP_BuildingCurriculumTime>> GetTimeByBuildingCurriculumId(int buildingCurriculumId)
        {
            return await _buildingCurriculumTime.Items.Where(d => d.BuildingCurriculumID == buildingCurriculumId).ToListAsync();
        }
    }
}
