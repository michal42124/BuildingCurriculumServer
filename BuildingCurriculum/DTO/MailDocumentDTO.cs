using BCDB;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
	public class MailDocumentDTO
	{
		
		public int MailDocumentID { get; set; }
		
		public int DocumentID { get; set; }
		public int MailID { get; set; }
		public MailDTO App_Mail { get; set; }
	}
}
