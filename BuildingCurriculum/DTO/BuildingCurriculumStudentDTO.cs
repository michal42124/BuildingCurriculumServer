namespace BuildingCurriculum.DTO
{
   public class BuildingCurriculumStudentDTO
{

    public int BuildingCurriculumStudentId { get; set; }
    public int? BuildingCurriculumID { get; set; }
    public int StudentId { get; set; }
    public int? GroupSemesterPerCourseID { get; set; }
    public int? TimeId { get; set; }
    public int? DayId { get; set; }
    public DateTime? DateCreated { get; set; }
    public DateTime? DateUpdated { get; set; }
}

}
