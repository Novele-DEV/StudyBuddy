using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class Student
    {
        public Guid StudentID { get; init; } = Guid.NewGuid();
        public required string StudentName { get; set; }
        public required string StudentLName { get; set; }
        public required string StudentEmail { get; set; }
        public required string HashedPassword { get; set; }

    }
}
