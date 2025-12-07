using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace BCDB
{
    public class APP_Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCourse { get; set; }
        public string? Name { get; set; }
        [ForeignKey("BuildingCurriculumContentsID")]
        public int? BuildingCurriculumContentsID { get; set; }
        [ForeignKey("IDProfession")]
        public int? ProfessionID { get; set; }
        public int? HoursPerWeek { get; set; }
        public int? Hours { get; set; }
        public double? Credits { get; set; }
        public int? Cost { get; set; }
        public double? MinimumScore { get; set; }
        public int? LearningStyleID { get; set; }
        public int? SchoolID { get; set; }
        public int? UserCreatedID { get; set; }
        public DateTime? DateCreate { get; set; }
        public int? UserUpdatedID { get; set; }
        public DateTime? DateUpdate { get; set; }
        public int? UniqueCodeID { get; set; }
        public int? YearbookID { get; set; }
        public string? Code { get; set; }
        public int? CoordinationTypeId { get; set; }
        public short? OrganizationalAffiliation { get; set; }//שיוך ארגוני
        public short? Education { get; set; }//השכלות
        public short? AssociateAcademicDegree { get; set; }//שיוך לתואר אקדמי
        public short? EducatEnglishLevelRequired { get; set; }//רמת אנגלית נדרשת
        public short? HebrewLevelRequired { get; set; }//רמת עברית נדרשת
        public short? PassingGradeGivesALevelOfHebrew { get; set; }//צ.עובר מקנה רמת עברית
        public short? FinalGradeEducation { get; set; }//ציון סופי להשכלה
        public short? Money { get; set; }//כספים:
        public int? AlternateCode { get; set; } //קוד חלופי
        public short? FetalAttendancePercentage { get; set; } //  נוכחות עובר%
        public short? LearningPoints { get; set; }//נקודות למידה
        public int? Capacity { get; set; }//קיבולת
        public int? PlannedNumberOfRegistrants { get; set; }//מספר נרשמים מתוכנן
        public int? CapacityArmorForWaiting { get; set; }//שריון קיבולת לממתינים
        public bool? OpeningConditionalOnNumberOfRegistrants { get; set; }//פתיחה מותנית במספר נרשמים
        public DateTime? Season { get; set; }//מועד
        public DateTime? StartDate { get; set; }//תאריך התחלה
        public DateTime? EndDate { get; set; }//תאריך סיום
        public short? SubjectFurtherEducation { get; set; }//נושא השתלמות
        public bool? NoObligationAttend { get; set; }//אין חובת נוכחות
        public string Color { get; set; }
    }
}
