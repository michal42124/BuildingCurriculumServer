using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class MailCoursePerGroupService
	{
		private readonly BaseRepository<APP_MailCoursePerGroup> _mailCoursePerGroup;

		public MailCoursePerGroupService(BaseRepository<APP_MailCoursePerGroup> mailCoursePerGroup)
		{
			_mailCoursePerGroup = mailCoursePerGroup;
		}

		public async Task<APP_MailCoursePerGroup> AddMailCoursePerGroup(APP_MailCoursePerGroup aPP_MailCoursePerGroup)
		{
			EntityEntry<APP_MailCoursePerGroup> result = _mailCoursePerGroup.Add(aPP_MailCoursePerGroup);
			await _mailCoursePerGroup.SaveChangesAsync();
			return result.Entity;
		}
	}
}
