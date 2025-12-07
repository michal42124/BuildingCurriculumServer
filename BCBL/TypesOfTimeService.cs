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
    public class TypesOfTimeService
    {
        private readonly BaseRepository<APP_TypesOfTime> _typesOfTime;

        public TypesOfTimeService(BaseRepository<APP_TypesOfTime> typesOfTime)
        {
            _typesOfTime = typesOfTime;
        }

        public async Task<APP_TypesOfTime> AddTypesOfTime(APP_TypesOfTime aPP_TypesOfTime)
        {
            EntityEntry<APP_TypesOfTime> result = _typesOfTime.Add(aPP_TypesOfTime);
            await _typesOfTime.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_TypesOfTime> GetTypesOfTimeByID(int id)
        {
            return await _typesOfTime.Items.FindAsync(id);
        }

        public async Task<List<APP_TypesOfTime>> GetTypesOfTime()
        {
            var result = await _typesOfTime.Items.ToListAsync();
            return result;
        }
        public async Task<APP_TypesOfTime> UpdateAsync(int id, APP_TypesOfTime entity)
        {
            entity.TypesOfTimeID = id;
            var saveTypesOfTime = _typesOfTime.Update(entity);
            await _typesOfTime.SaveChangesAsync();
            return saveTypesOfTime.Entity;
        }
        public async Task DeleteAsync(int id)
        {
            _typesOfTime.RemoveById(id);
            await _typesOfTime.SaveChangesAsync();
        }
    }
}
