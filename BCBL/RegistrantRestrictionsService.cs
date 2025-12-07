using BCDAL;
using BCDAL.Migrations;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
	public class RegistrantRestrictionsService
	{
		private readonly BaseRepository<App_RegistrantRestrictions> _registrantRestrictions;
		public RegistrantRestrictionsService(BaseRepository<App_RegistrantRestrictions> registrantRestrictions)
		{
			_registrantRestrictions = registrantRestrictions;
		}

		public async Task<App_RegistrantRestrictions> AddRegistrantRestrictions(App_RegistrantRestrictions appRegistrantRestrictions)
		{
			EntityEntry<App_RegistrantRestrictions> result = _registrantRestrictions.Add(appRegistrantRestrictions);
			await _registrantRestrictions.SaveChangesAsync();
			return result.Entity;
		}
	}
}
