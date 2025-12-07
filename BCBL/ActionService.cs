using BCDAL;
using BCDB;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class ActionService
    {

        private readonly BaseRepository<APP_Action> _action;


        public ActionService(BaseRepository<APP_Action> APP_Action)
        {
            _action = APP_Action;
        }

        public async Task<List<APP_Action>> GetActionsBySchoolId(int schoolId)
        {
            return await _action.Items.Where(a=>a.SchoolId==schoolId).ToListAsync();
        }

        public async Task<APP_Action?> GetActionById(int actionId)
        {
            return await _action.Items.FindAsync(actionId);
        }

        public async Task<APP_Action> AddAction(APP_Action action)
        {
            action.DateUpdated = null;
            EntityEntry<APP_Action> result = _action.Add(action);
            await _action.SaveChangesAsync();
            return result.Entity;
        }

        /// <summary>
        /// פונקצית הפעלת פעולה
        /// https://docs.google.com/document/d/1qHF57JMXbGIauyQo7vu4xdxTrTOIvqzHdmAsLyHY3TQ/edit#bookmark=id.7bttf4vgests
        /// </summary>
        /// <param name="actionId">קוד הפעולה</param>
        /// <param name="listUsers">רשימת משתמשים עבורם הפעולה תופעל</param>
        /// <returns></returns>
        public async Task<string?> executeAction(int actionId, List<APP_UserPerSchool> listUsers)
        {
            APP_Action? action =await GetActionById(actionId);
            if (action == null)
            {
                return null;
            }
            switch (action.ActionType)
            {
                case eActionType.SendEmail:
                    return await SendEmail(action, listUsers);
                case eActionType.SendCall:
                    return await SendCall(action, listUsers);
                case eActionType.VoiceSpace:
                    return await VoiceSpace(action, listUsers);
                case eActionType.UploadMessage:
                    return await UploadMessage(action, listUsers);
                default: return null;
            }

        }
        /// <summary>
        /// שליחת מייל
        /// קישור לאפיון
        /// https://docs.google.com/document/d/1qHF57JMXbGIauyQo7vu4xdxTrTOIvqzHdmAsLyHY3TQ/edit#bookmark=id.7j7nmo25q1u9
        /// </summary>
        /// <param name="action">הפעולה שצריכה להתבצע - פעולה מסוג מייל</param>
        /// <param name="listUsers">רשימת משתמשים שלהם ישלח המייל</param>
        /// <returns>מיקום קובץ הלוג עם סטטוס הפעולה</returns>
        public async Task<string?> SendEmail(APP_Action action, List<APP_UserPerSchool> listUsers)
        {
            //המייל אמור להשלף לפי המוסד
            string FromMail = "more21automail@gmail.com";

            //string FromMail = "finallproject1@gmail.com";
            //string emailTo = toEmail;
           
            MailMessage mail = new MailMessage();
            //הגדרה שגוף המייל יהיה מסוג HTML
            mail.IsBodyHtml = true;
            //כתובת המייל שמשם נשלח - השם שיוצג נלקח מהנתון על הפעולה
            mail.From = new MailAddress(FromMail, action.FromDisplayName);
            //רשימת המיילים שלשם המייל ישלח
            listUsers.ForEach(user =>
            {
                mail.To.Add(user.ContactInformation.Email);
            });
            //כותרת המייל
            mail.Subject = action.MailSubject;
            //גוף המייל
            mail.Body = action.MailBody;
            // mail.ReplyToList.Add("more21service@gmail.com");
            SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
            SmtpServer.Port = 587;
            SmtpServer.UseDefaultCredentials = false;
     
            //ישונה בהתאם למייל של המוסד
            SmtpServer.Credentials = new System.Net.NetworkCredential("more21automail@gmail.com", "gnhkhpeofjltfdca");
            
            SmtpServer.EnableSsl = true;

            //צירוף מסמכים סגורים
            if(action.ClosedAttachment != null) {
                 // Attach the file
                Attachment attachment = new Attachment(action.ClosedAttachment, MediaTypeNames.Application.Octet);
                mail.Attachments.Add(attachment);
            }
            //צירוף מסמכים סגורים אישיים
            if (action.ClosedPrivateAttachment != null)
            {
                //כאן צריך להוסיף טיפול במסמכים אישיים סגורים
            }
            //צירוף מסמכים פתוחים
            if (action.OpenPrivateAttachment != null)
            {
                //כאן צריך להוסיף טיפול במסמכים אישיים פתוחים
            }
            //רשימת המיילים בעותק
            if(action.CcList != null)
            {
                List<string> ccList = action.CcList.Split(';').ToList();
                ccList.ForEach(cc =>
                {
                    mail.CC.Add(cc);
                });
            }
            //רשימת המיילים בעותק מוסתר
            if (action.BccList != null)
            {
                List<string> BccList = action.BccList.Split(';').ToList();
                BccList.ForEach(bcc =>
                {
                    mail.Bcc.Add(bcc);
                });
            }
            try
            {
                SmtpServer.Send(mail);
                return "success!";
            }
            catch (Exception ex)
            {
                return "Email sending failed: " + ex.Message;
            }
            finally
            {
                mail.Dispose();
                SmtpServer.Dispose();
            }
            
        }
        public async Task<string?> SendCall(APP_Action action, List<APP_UserPerSchool> listUsers)
        {
            return null;
        }
        public async Task<string?> UploadMessage(APP_Action action, List<APP_UserPerSchool> listUsers)
        {
            return null;
        }
        public async Task<string?> VoiceSpace(APP_Action action, List<APP_UserPerSchool> listUsers)
        {
            return null;
        }

    }
}
