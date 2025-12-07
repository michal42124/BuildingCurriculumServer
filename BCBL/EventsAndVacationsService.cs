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
    public class EventsAndVacationsService
    {
        private readonly BaseRepository<APP_EventsAndVacations> _eventsAndVacations;

        public EventsAndVacationsService(BaseRepository<APP_EventsAndVacations> eventsAndVacations)
        {
            _eventsAndVacations = eventsAndVacations;
        }

        public async Task<APP_EventsAndVacations> AddEventsAndVacations(APP_EventsAndVacations aPP_EventsAndVacations)
        {
            EntityEntry<APP_EventsAndVacations> result = _eventsAndVacations.Add(aPP_EventsAndVacations);
            await _eventsAndVacations.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_EventsAndVacations> GetEventsAndVacationsByID(int id)
        {
            return await _eventsAndVacations.Items.FindAsync(id);
        }

        public async Task<List<APP_EventsAndVacations>> GetEventsAndVacationsBySchoolID(int schoolID)
        {
            return await _eventsAndVacations.Items .Where(x => x.SchoolID == schoolID) .ToListAsync();
        }

        public async Task<List<APP_EventsAndVacations>> GetEventsAndVacations()
        {
            var result = await _eventsAndVacations.Items.ToListAsync();
            return result;
        }
        public async Task<APP_EventsAndVacations> UpdateAsync(int id, APP_EventsAndVacations entity)
        {
            entity.EventsAndVacationsID = id;
            var saveEventsAndVacations = _eventsAndVacations.Update(entity);
            await _eventsAndVacations.SaveChangesAsync();
            return saveEventsAndVacations.Entity;
        }
        public async Task DeleteAsync(int id)
        {
            _eventsAndVacations.RemoveById(id);
            await _eventsAndVacations.SaveChangesAsync();
        }
    }
}
