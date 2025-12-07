using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Azure;
using Azure.Communication.Email;
using System.Runtime.CompilerServices;
using System.Data.Common;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Net.Mail;
using System.Net.Mime;

namespace BCBL
{
	public class MailService
	{

		private readonly BaseRepository<APP_Mail> _mail;
		private readonly string connectionString;
        private readonly EmailClient emailClient;

        public MailService(BaseRepository<APP_Mail> mail)
		{
           string value = Environment.GetEnvironmentVariable("COMMUNICATION_SERVICES_CONNECTION_STRING");
            // If necessary, create it.
            if (value == null)
            {
                Environment.SetEnvironmentVariable("COMMUNICATION_SERVICES_CONNECTION_STRING",
                    "endpoint=https://mailsend.unitedstates.communication.azure.com/;accesskey=Rtbn+AY+EnPKtff2eln4m6Hsq9i/XcXVDi2qqMq4yTP6WyeSqD9vcyYdZk1JZ+/U8f/QsSA5FXbDzHpmN3sNLQ==");
            }
            _mail = mail;
            // This code retrieves your connection string from an environment variable.
            connectionString = Environment.GetEnvironmentVariable("COMMUNICATION_SERVICES_CONNECTION_STRING");
            emailClient = new EmailClient(connectionString);
        }

		public async Task<APP_Mail> AddMail(APP_Mail aPP_Mail)
		{
			EntityEntry<APP_Mail> result = _mail.Add(aPP_Mail);
			await _mail.SaveChangesAsync();
			return result.Entity;
		}



		public async Task sendEmail(string recipientAddress,string subject,string htmlContent,string plainTextContent)
		{


			EmailSendOperation emailSendOperation = emailClient.Send(
				WaitUntil.Completed,
				senderAddress: "asmmore21@gmail.com",
				recipientAddress: recipientAddress,
				subject: subject,
				htmlContent: htmlContent,
				plainTextContent: plainTextContent);
		}


        public void SendEmailWithAttachment(string toEmail, string subject, string body, string attachmentPath)
        {
            string FromMail = "more21automail@gmail.com";
            
            //string FromMail = "finallproject1@gmail.com";
            string emailTo = toEmail;
            MailMessage mail = new MailMessage();
            mail.IsBodyHtml = true;
            mail.From = new MailAddress(FromMail, " More21 Auto Mail");
            mail.To.Add(emailTo);
            mail.Subject = subject;
            mail.Body = body;
            // mail.ReplyToList.Add("more21service@gmail.com");
            SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
            SmtpServer.Port = 587;
            SmtpServer.UseDefaultCredentials = false;
            //SmtpServer.DeliveryFormat= SmtpDeliveryFormat.International;
            SmtpServer.Credentials = new System.Net.NetworkCredential("more21automail@gmail.com", "gnhkhpeofjltfdca");
            //SmtpServer.Credentials = new System.Net.NetworkCredential("more21automail@gmail.com", "16040010");
            //SmtpServer.Credentials = new System.Net.NetworkCredential("finallproject1@gmail.com", "finallProject11");

            //using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            //{
            //    smtp.Credentials = new NetworkCredential("ravcevel.system@gmail.com", "Sari-30020010");
            //    smtp.EnableSsl = true;
            //    smtp.Send(mail);
            //}
            SmtpServer.EnableSsl = true;

            // Attach the file
            Attachment attachment = new Attachment(attachmentPath, MediaTypeNames.Application.Octet);
            mail.Attachments.Add(attachment);

            try
            {
                SmtpServer.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email sending failed: " + ex.Message);
                throw ex;
            }
            finally
            {
                mail.Dispose();
                SmtpServer.Dispose();
            }
        }
    }

}

