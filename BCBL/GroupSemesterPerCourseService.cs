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
    public class GroupSemesterPerCourseService
    {
        private readonly BaseRepository<APP_GroupSemesterPerCourse> _groupSemesterPerCourse;

        public GroupSemesterPerCourseService(BaseRepository<APP_GroupSemesterPerCourse> groupSemesterPerCourse)
        {
            _groupSemesterPerCourse = groupSemesterPerCourse;
        }

        public async Task<APP_GroupSemesterPerCourse> AddGroupSemesterPerCourse(APP_GroupSemesterPerCourse aPP_GroupSemesterPerCourse)
        {
            EntityEntry<APP_GroupSemesterPerCourse> result = _groupSemesterPerCourse.Add(aPP_GroupSemesterPerCourse);
            await _groupSemesterPerCourse.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_GroupSemesterPerCourse> GetGroupSemesterPerCourseByID(int id)
        {
            return await _groupSemesterPerCourse.Items.Include(g=>g.APP_Course).FirstOrDefaultAsync(g=>id==g.IDGroupSemesterPerCourse);
        }

        public async Task<List<APP_GroupSemesterPerCourse>> GetGroupSemesterPerCourse()
        {
            var result = await _groupSemesterPerCourse.Items.ToListAsync();
            return result;
        }
    }
}
