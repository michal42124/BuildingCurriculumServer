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
    public class BuildingCurriculumCourseService
    {
        private readonly BaseRepository<APP_BuildingCurriculumCourse> _buildingCurriculumCourse;

        public BuildingCurriculumCourseService(BaseRepository<APP_BuildingCurriculumCourse> buildingCurriculumCourse)
        {
            _buildingCurriculumCourse = buildingCurriculumCourse;
        }
        public async Task<APP_BuildingCurriculumCourse> AddBuildingCurriculumCourse(APP_BuildingCurriculumCourse aPP_BuildingCurriculumCourse)
        {
            EntityEntry<APP_BuildingCurriculumCourse> result = _buildingCurriculumCourse.Add(aPP_BuildingCurriculumCourse);
            await _buildingCurriculumCourse.SaveChangesAsync();
            return result.Entity;
        }
       
        public async Task<APP_BuildingCurriculumCourse> GetBuildingCurriculumCourseByID(int buildingCurriculumID)
        {
            return await _buildingCurriculumCourse.Items.FindAsync(buildingCurriculumID);
        }

        public async Task<List<APP_BuildingCurriculumCourse>> GetBuildingCurriculumCourse()
        {
            var result = await _buildingCurriculumCourse.Items.ToListAsync();
            return result;
        }

        public async Task<List<APP_GroupSemesterPerCourse>> GetGroupSemesterPerCourseByBuildingCurriculumId(int buildingCurriculumId)
        {
            var buildingCurriculumCourses = _buildingCurriculumCourse.Items
                .Where(b => b.BuildingCurriculumID == buildingCurriculumId).Include(c => c.APP_GroupSemesterPerCourse).ThenInclude(c => c.APP_Course)
                .ToList();

            var groupSemesterPerCourses = buildingCurriculumCourses.Select(c => c.APP_GroupSemesterPerCourse).ToList();
            return groupSemesterPerCourses;
        }
    }
}
