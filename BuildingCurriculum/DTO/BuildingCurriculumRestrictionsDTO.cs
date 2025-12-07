namespace BuildingCurriculum.DTO
{
    public class BuildingCurriculumRestrictionsDTO
    {
        public int? BuildingCurriculumID { get; set; }
        public float? Min { get; set; }
        public float? Max { get; set; }
        public bool? Required { get; set; }
        public short? Percentage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Bigger_than { get; set; }
        public int? Smaller_than { get; set; }
        public int? Equal { get; set; }
        public short? FieldID { get; set; }
    }
}
