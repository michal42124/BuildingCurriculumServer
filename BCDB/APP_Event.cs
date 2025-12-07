using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    public class APP_Event//מחלקה זו עדיין לא מושלמת (אין לה את כל הקישורים וכו
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEvent { get; set; }
        public string EventName { get; set; }// – שם האירוע
        public int EventTypeId { get; set; }// – מקושר לטבלת סוג ארוע Tab_EventType
        public DateTime EventTimeFrom { get; set; }// – שעת ותאריך תחילת האירוע
        public DateTime EventTimeTo { get; set; }// – שעת ותאריך סוף האירוע
        public int SchoolId { get; set; }

    }
}
