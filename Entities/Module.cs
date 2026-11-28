using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Entities
{
    public class Module
    {
        public required string ModuleCode { get; set; }
        public required string ModuleName { get; set; }
        public DateTime? ModuleDuration { get; init; } = null;
        public required int ModuleDifficultyScore { get; set; }
    }
}
