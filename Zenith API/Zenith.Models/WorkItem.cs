using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenith.Models
{
    public class WorkItem : BaseEntity
    {
        public long ProjectId { get; set; }
        public long StateId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public long? AssigneeUserId { get; set; }
    }
}
