using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace BCBL
{
    public class BuildingCurriculumStudentService
    {
        private readonly BaseRepository<APP_BuildingCurriculumStudent> _buildingCurriculumStudent;

        public BuildingCurriculumStudentService(BaseRepository<APP_BuildingCurriculumStudent> buildingCurriculumStudent)
        {
            _buildingCurriculumStudent = buildingCurriculumStudent;
        }
        public async Task<APP_BuildingCurriculumStudent> AddBuildingCurriculumStudent(APP_BuildingCurriculumStudent aPP_BuildingCurriculumStudent)
        {
            EntityEntry<APP_BuildingCurriculumStudent> result = _buildingCurriculumStudent.Add(aPP_BuildingCurriculumStudent);
            await _buildingCurriculumStudent.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_BuildingCurriculumStudent> GetBuildingCurriculumStudentByID(int buildingCurriculumStudentByID)
        {
            return await _buildingCurriculumStudent.Items.FindAsync(buildingCurriculumStudentByID);
        }

        public async Task<List<APP_BuildingCurriculumStudent>> GetBuildingCurriculumStudent()
        {
            var result = await _buildingCurriculumStudent.Items.ToListAsync();
            return result;
        }


    }
}