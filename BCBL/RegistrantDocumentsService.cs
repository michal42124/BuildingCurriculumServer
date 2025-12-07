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
	public class RegistrantDocumentsService
	{
		private readonly BaseRepository<App_RegistrantDocuments> _registrantDocuments;
		public RegistrantDocumentsService(BaseRepository<App_RegistrantDocuments> registrantDocuments)
		{
			_registrantDocuments = registrantDocuments;
		}

		public async Task<List<App_RegistrantDocuments>> AddRegistrantDocuments(List<App_RegistrantDocuments> appRegistrantDocuments)
		{
			List<App_RegistrantDocuments> result = _registrantDocuments.AddOrUpdateList(appRegistrantDocuments);
			await _registrantDocuments.SaveChangesAsync();
			return result;
		}
	}
}
