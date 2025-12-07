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
    public class DraftBuildingCurriculumStudentService
    {
        private readonly BaseRepository<APP_DraftBuildingCurriculumStudent> _draftBuildingCurriculumStudent;

        public DraftBuildingCurriculumStudentService(BaseRepository<APP_DraftBuildingCurriculumStudent> draftBuildingCurriculumStudent)
        {
            _draftBuildingCurriculumStudent = draftBuildingCurriculumStudent;
        }
        public async Task<APP_DraftBuildingCurriculumStudent> AddDraftBuildingCurriculumStudent(APP_DraftBuildingCurriculumStudent aPP_DraftBuildingCurriculumStudent)
        {
            EntityEntry<APP_DraftBuildingCurriculumStudent> result = _draftBuildingCurriculumStudent.Add(aPP_DraftBuildingCurriculumStudent);
            await _draftBuildingCurriculumStudent.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_DraftBuildingCurriculumStudent> GetDraftBuildingCurriculumStudentByID(int draftBuildingCurriculumStudentByID)
        {
            return await _draftBuildingCurriculumStudent.Items.FindAsync(draftBuildingCurriculumStudentByID);
        }

        public async Task<List<APP_DraftBuildingCurriculumStudent>> GetDraftBuildingCurriculumStudent()
        {
            var result = await _draftBuildingCurriculumStudent.Items.ToListAsync();
            return result;
        }
    }
}
