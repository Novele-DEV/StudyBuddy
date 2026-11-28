using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public enum AssessmentType
    {
        Lab,
        Test,
        Assignment,
        Exam,
        Quiz
    }
    public class Assessment
    {
        public required Guid AssessmentID { get; init; } = Guid.NewGuid();
        public required string ModuleCode { get; set; }
        public string AssessmentTitle { get; set; }
        public required int AssessmentWeight { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime AvailableFrom { get; set; }
        public float MaxMark { get; set; }
        public float MarkObtained { get; set; }
        public required AssessmentType AssessmentType { get; set; }
    }
}
