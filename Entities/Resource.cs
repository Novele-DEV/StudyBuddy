using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class Resource
    {
        public Guid ResourceID { get; init; } = Guid.NewGuid();
        public required string ModuleCode { get; set; }
        public byte[] ResourceFile {get; set;}

    }
}
