using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class PurposeStudiesService
    {
        private readonly BaseRepository<TAB_PurposeStudies> _purposeStudies;
        public PurposeStudiesService(BaseRepository<TAB_PurposeStudies> purposeStudies)
        {
            _purposeStudies = purposeStudies;
        }
        public async Task<List<TAB_PurposeStudies>> GetPurposeStudies()
        {
            var result = await _purposeStudies.Items.ToListAsync();
            return result;
        }
    }
}
