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
	public class GeneralRestrictionsService
	{
		private readonly BaseRepository<APP_GeneralRestrictions> _generalRestrictions;

		public GeneralRestrictionsService(BaseRepository<APP_GeneralRestrictions> generalRestrictions)
		{
			_generalRestrictions = generalRestrictions;
		}
		public async Task<APP_GeneralRestrictions> AddGeneralRestrictions(APP_GeneralRestrictions aPP_GeneralRestrictions)
		{
			EntityEntry<APP_GeneralRestrictions> result = _generalRestrictions.Add(aPP_GeneralRestrictions);
			await _generalRestrictions.SaveChangesAsync();
			return result.Entity;
		}

		public async Task<APP_GeneralRestrictions> GetGeneralRestrictionsByID(int GeneralRestrictionsID)
		{
			return await _generalRestrictions.Items.FindAsync(GeneralRestrictionsID);
		}

		public async Task<List<APP_GeneralRestrictions>> GetGeneralRestrictions()
		{
			var result = await _generalRestrictions.Items.ToListAsync();
			return result;
		}
	}
}
