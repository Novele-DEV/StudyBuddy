using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class StudySession
    {
        public Guid StudySessionID { get; init; } = Guid.NewGuid();

        public int WorkDayID { get; set; }

        public Guid TopicID { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public TimeSpan Duration { get; set; }
    }
}
