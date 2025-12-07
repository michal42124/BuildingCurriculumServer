using BCDAL;
using BCDB;
using DocumentFormat.OpenXml.Features;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class EventsTypeService
    {
        private readonly BaseRepository<T_EventsType> _eventsType;
        public EventsTypeService(BaseRepository<T_EventsType> eventsType)
        {
            _eventsType = eventsType;
        }
        public async Task<List<T_EventsType>> GetEventsType()
        {
            var result = await _eventsType.Items.ToListAsync();
            return result;
        }
    }
}
