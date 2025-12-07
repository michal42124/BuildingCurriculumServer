using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_UsersPerSchedueledTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUsersPerScheduledTask { get; set; }
        [ForeignKey("IdScheduledTask")]
        public int ScheduledTaskId { get; set; }// – מקושר לטבלת פעולות מתוזמנות App_scheduledTask
        public App_ScheduledTask ScheduledTask { get; set; }
        [ForeignKey("IduserPerSchool")]
        public int UserId { get; set; }// – מקושר לטבלת משתמשים App_usersPerYearbook
        public APP_UserPerSchool User { get; set; }
    }
}
