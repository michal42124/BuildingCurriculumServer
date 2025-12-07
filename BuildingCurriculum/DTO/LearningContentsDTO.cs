using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BuildingCurriculum.DTO
{
    public class LearningContentsDTO
    {
        public int? IdLearningContents { get; set; }
        public string? LearningContentsName { get; set; }
        public int? schoolId { get; set; }
    }
}
