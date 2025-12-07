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
    public class MeetingTimesService
    {
        private readonly BaseRepository<APP_MeetingTimes> _meetingTimes;

        public MeetingTimesService(BaseRepository<APP_MeetingTimes> meetingTimes)
        {
            _meetingTimes = meetingTimes;
        }

        public async Task<APP_MeetingTimes> AddMeetingTimes(APP_MeetingTimes aPP_MeetingTimes)
        {
            EntityEntry<APP_MeetingTimes> result = _meetingTimes.Add(aPP_MeetingTimes);
            await _meetingTimes.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_MeetingTimes> GetMeetingTimesByID(int id)
        {
            return await _meetingTimes.Items.FindAsync(id);
        }

        public async Task<List<APP_MeetingTimes>> GetMeetingTimes()
        {
            var result = await _meetingTimes.Items.ToListAsync();
            return result;
        }
    }
}
