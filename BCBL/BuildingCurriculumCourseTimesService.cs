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
    public class BuildingCurriculumCourseTimesService
    {


        private readonly BaseRepository<APP_BuildingCurriculumCourseTimes> _buildingCurriculumCourseTimes;
        private readonly BaseRepository<APP_GroupSemesterPerCourse> _groupSemesterPerCourse;
        private readonly BuildingCurriculumCourseService _buildingCurriculumCourseService;


        public BuildingCurriculumCourseTimesService(BaseRepository<APP_BuildingCurriculumCourseTimes> buildingCurriculumCourseTimes, BaseRepository<APP_GroupSemesterPerCourse> groupSemesterPerCourse, BuildingCurriculumCourseService buildingCurriculumCourseService)
        {
            _buildingCurriculumCourseTimes = buildingCurriculumCourseTimes;
            _groupSemesterPerCourse = groupSemesterPerCourse;
            _buildingCurriculumCourseService = buildingCurriculumCourseService;
        }

        public async Task<List<APP_BuildingCurriculumCourseTimes>> GetBuildingCurriculumCourseTimesByGroupSemesterId(int groupSemesterId)
        {
            return await _buildingCurriculumCourseTimes.Items.Include(g => g.APP_GroupSemesterPerCourse).ThenInclude(c => c.APP_Course).Include(d => d.T_Days).Where(b => b.GroupSemesterPerCoursId == groupSemesterId).ToListAsync();
        }

        public async Task<List<APP_BuildingCurriculumCourseTimes>> GetAllBuildingCurriculumCourseTimesIncludeGroupSemesterPerCourse(int buildingCurriculumId)
        {
            var groupSemesterPerCourseList = await _buildingCurriculumCourseService.GetGroupSemesterPerCourseByBuildingCurriculumId(buildingCurriculumId);
            List<APP_BuildingCurriculumCourseTimes> groupSemesterJoinCourseTime = new List<APP_BuildingCurriculumCourseTimes>();
            foreach (var groupSemesterPerCourse in groupSemesterPerCourseList)
            {
                var item = await GetBuildingCurriculumCourseTimesByGroupSemesterId(groupSemesterPerCourse.IDGroupSemesterPerCourse);
                foreach (var gs in item)
                {
                    groupSemesterJoinCourseTime.Add(gs);
                }

            }
            return groupSemesterJoinCourseTime;
        }
    }
}
