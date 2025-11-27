using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenith.Models
{
    public class WorkflowState : BaseEntity
    {
        public long ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
