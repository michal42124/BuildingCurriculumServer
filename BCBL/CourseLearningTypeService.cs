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
    public class CourseLearningTypeService
    {
        private readonly BaseRepository<APP_CourseLearningType> _courseLearningType;

        public CourseLearningTypeService(BaseRepository<APP_CourseLearningType> courseLearningType)
        {
            _courseLearningType = courseLearningType;
        }
        public async Task<APP_CourseLearningType> AddCourseLearningType(APP_CourseLearningType aPP_CourseLearningType)
        {
            EntityEntry<APP_CourseLearningType> result = _courseLearningType.Add(aPP_CourseLearningType);
            await _courseLearningType.SaveChangesAsync();
            return result.Entity;
        }
      
        public async Task<APP_CourseLearningType> GetCourseLearningTypeByID(int courseLearningTypeID)
        {
            return await _courseLearningType.Items.FindAsync(courseLearningTypeID);
        }

        public async Task<List<APP_CourseLearningType>> GetCourseLearningType()
        {
            var result = await _courseLearningType.Items.ToListAsync();
            return result;
        }




    }
}
