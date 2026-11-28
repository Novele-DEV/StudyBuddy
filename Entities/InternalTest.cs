using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class InternalTest
    {
        public Guid TestID { get; init; } = Guid.NewGuid();
        public required Guid TopicID { get; set; } //FK
        public float TestGrade { get; set; }
        public byte[] TestPaper { get; set; }
        public byte[] TestMemo { get; set; } //- research datatypes
    }
}
