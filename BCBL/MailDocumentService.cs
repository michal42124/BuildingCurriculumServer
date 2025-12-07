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
	public class MailDocumentService
	{
		private readonly BaseRepository<APP_MailDocument> _mailDocument;

		public MailDocumentService(BaseRepository<APP_MailDocument> mailDocument)
		{
			_mailDocument = mailDocument;
		}

		public async Task<APP_MailDocument> AddMailDocument(APP_MailDocument aPP_MailDocument)
		{
			EntityEntry<APP_MailDocument> result = _mailDocument.Add(aPP_MailDocument);
			await _mailDocument.SaveChangesAsync();
			return result.Entity;
		}



	}
}
