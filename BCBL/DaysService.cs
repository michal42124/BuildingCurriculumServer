using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class DaysService
	{
		private readonly BaseRepository<T_Days> _days;
		public DaysService(BaseRepository<T_Days> days)
		{
			_days = days;
		}
		public async Task<List<T_Days>> GetDays()
		{
			var result = await _days.Items.ToListAsync();
			return result;
		}
	}
}
