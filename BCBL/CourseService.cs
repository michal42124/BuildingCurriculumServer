using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;

namespace BCBL
{
    public class CourseService
    {
        private readonly BaseRepository<APP_Course> _course;

        public CourseService(BaseRepository<APP_Course> course)
        {
            _course = course;
        }

        public async Task<APP_Course> AddCourse(APP_Course aPP_Course)
        {
            EntityEntry<APP_Course> result = _course.Add(aPP_Course);
            await _course.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_Course> GetCourseByID(int buildingCurriculumID)
        {
            return await _course.Items.FindAsync(buildingCurriculumID);
        }

        public async Task<List<APP_Course>> GetCourse()
        {
            var result = await _course.Items.ToListAsync();
            return result;
        }
        public async Task<Dictionary<int,string>> GetAllCoursesIdAndName()
        {
            Dictionary<int,string> d=new Dictionary<int,string>(); 
            var result = await _course.Items.ToListAsync();

           foreach (var item in result)
	       {
              d.Add(item.IDCourse, item.Name);
	       }
           return d;
        }

    }
}

