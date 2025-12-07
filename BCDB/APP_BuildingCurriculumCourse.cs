using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCDB
{
    [Table("APP_BuildingCurriculumCourse", Schema = "Curr")]
    public class APP_BuildingCurriculumCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int BuildingCurriculumCourseID { get; set; }
        [ForeignKey("APP_BuildingCurriculum")]
        public int? BuildingCurriculumID { get; set; }
        public APP_BuildingCurriculum? APP_BuildingCurriculum { get; set; }
        [ForeignKey("APP_GroupSemesterPerCourse")]
        public int? GroupSemesterPerCourseID { get; set; }
        public APP_GroupSemesterPerCourse? APP_GroupSemesterPerCourse { get; set; }
        public DateTime InsertDate { get; set; }
        public int UserCreated { get; set; }
        public DateTime UpdateDate { get; set; }
        public int UserUpdate { get; set; }

        ///////new:
        //public short OrganizationalAffiliation { get; set; }//שיוך ארגוני
        //public short Education { get; set; }//השכלות
        //public short AssociateAcademicDegree { get; set; }//שיוך לתואר אקדמי
        //public short EducatEnglishLevelRequired { get; set; }//רמת אנגלית נדרשת
        //public short HebrewLevelRequired { get; set; }//רמת עברית נדרשת
        //public short PassingGradeGivesALevelOfHebrew { get; set; }//צ.עובר מקנה רמת עברית
        //public short FinalGradeEducation { get; set; }//ציון סופי להשכלה
        //public short Money { get; set; }//כספים:
        //public int AlternateCode { get; set; } //קוד חלופי
        //public short FetalAttendancePercentage { get; set; } //  נוכחות עובר%
        //public short LearningPoints { get; set; }//נקודות למידה
        //public int Capacity { get; set; }//קיבולת
        //public int PlannedNumberOfRegistrants { get; set; }//מספר נרשמים מתוכנן
        //public int CapacityArmorForWaiting { get; set; }//שריון קיבולת לממתינים
        //public bool OpeningConditionalOnNumberOfRegistrants { get; set; }//פתיחה מותנית במספר נרשמים
        //public DateOnly Season { get; set; }//מועד
        //public DateOnly StartDate { get; set; }//תאריך התחלה
        //public DateOnly EndDate { get; set; }//תאריך סיום
        //public short SubjectFurtherEducation { get; set; }//נושא השתלמות
        //public bool NoObligationAttend { get; set; }//אין חובת נוכחות
    }
}
