using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class WorkDay
    {
        public int WorkDayID { get; set; }

        public DateOnly StudyDate { get; set; }

        public TimeSpan TargetDuration { get; set; }

        public TimeSpan ActualDuration { get; set; }
    }
}
