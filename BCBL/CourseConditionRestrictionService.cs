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
    public class CourseConditionRestrictionService
    {
        private readonly BaseRepository<APP_CourseConditionRestriction> _courseConditionRestriction;
        public CourseConditionRestrictionService(BaseRepository<APP_CourseConditionRestriction> courseConditionRestriction)
        {
            _courseConditionRestriction = courseConditionRestriction;
        }

        public async Task<APP_CourseConditionRestriction> GetCourseConditionRestrictionsByID(int CourseRestrictionsID)
        {
            return await _courseConditionRestriction.Items.FindAsync(CourseRestrictionsID);
        }
        public async Task<List<APP_CourseConditionRestriction>> GetCourseConditionRestrictions()
        {

            var result = await _courseConditionRestriction.Items.ToListAsync();
            return result;
        }

        public async Task<APP_CourseConditionRestriction> AddCourseRestrictions(APP_CourseConditionRestriction aPP_CourseConditionRestrictions)
        {
            EntityEntry<APP_CourseConditionRestriction> result = _courseConditionRestriction.Add(aPP_CourseConditionRestrictions);
            await _courseConditionRestriction.SaveChangesAsync();
            return result.Entity;
        }

    }
}
