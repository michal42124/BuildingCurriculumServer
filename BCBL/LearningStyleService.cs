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
    public class LearningStyleService
    {
        private readonly BaseRepository<T_LearningStyle> _learningStyle;
        public LearningStyleService(BaseRepository<T_LearningStyle> learningStyle)
        {
            _learningStyle = learningStyle;
        }
        public async Task<List<T_LearningStyle>> GetLearningStyle()
        {
            var result = await _learningStyle.Items.ToListAsync();
            return result;
        }
    }
}
