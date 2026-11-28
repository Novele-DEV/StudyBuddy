using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class Topic
    {
        public Guid TopicID { get; init; } = Guid.NewGuid();
        public required string ModuleCode { get; set; } //FK
        public required string TopicName { get; set; }
        public int? TopicDifficultyScore { get; set; }
        public Guid? ParentTopicID { get; set; }
        public float? ProfieciencyScore { get; set; }//out of 10, 2-decimal precision

    }
}
