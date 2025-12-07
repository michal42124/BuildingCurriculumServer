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
    public class LearningContentsService
    {
        private readonly BaseRepository<Tab_LearningContents> _learningContents;
        public LearningContentsService(BaseRepository<Tab_LearningContents> learningContents)
        {
            _learningContents = learningContents;
        }
        public async Task<List<Tab_LearningContents>> GetLearningContents()
        {
            var result = await _learningContents.Items.ToListAsync();
            return result;
        }
    }
}
