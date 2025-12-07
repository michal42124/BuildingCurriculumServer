using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class CourseRestrictionService
    {
        private readonly BaseRepository<APP_CourseRestrictions> _courseRestrictions;
        public CourseRestrictionService(BaseRepository<APP_CourseRestrictions> courseRestrictions)
        {
            _courseRestrictions = courseRestrictions;
        }



        public async Task<APP_CourseRestrictions> GetCourseRestrictionsByID(int CourseRestrictionsID)
        {
            return await _courseRestrictions.Items.FindAsync(CourseRestrictionsID);
        }
        public async Task<List<APP_CourseRestrictions>> GetCourseRestrictions()
        {
            var result = await _courseRestrictions.Items.ToListAsync();
            return result;
        }

        public async Task<APP_CourseRestrictions> AddCourseRestrictions(APP_CourseRestrictions aPP_CourseRestrictions)
        {
            EntityEntry<APP_CourseRestrictions> result = _courseRestrictions.Add(aPP_CourseRestrictions);
            await _courseRestrictions.SaveChangesAsync();
            return result.Entity;
        }
        
       
    }
}





