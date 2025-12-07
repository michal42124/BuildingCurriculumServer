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
	public class LimitationCoursesService
	{
		private readonly BaseRepository<APP_LimitationCourses> _limitationCourses;
		public LimitationCoursesService(BaseRepository<APP_LimitationCourses> limitationCourses)
		{
			_limitationCourses = limitationCourses;
		}



		public async Task<APP_LimitationCourses> GetLimitationCoursesByID(int limitationCoursesID)
		{
			return await _limitationCourses.Items.FindAsync(limitationCoursesID);
		}
		public async Task<List<APP_LimitationCourses>> GetLimitationCourses()
		{
			var result = await _limitationCourses.Items.ToListAsync();
			return result;
		}

		public async Task<APP_LimitationCourses> AddLimitationCourses(APP_LimitationCourses aPP_LimitationCourses)
		{
			EntityEntry<APP_LimitationCourses> result = _limitationCourses.Add(aPP_LimitationCourses);
			await _limitationCourses.SaveChangesAsync();
			return result.Entity;
		}
	}
}
