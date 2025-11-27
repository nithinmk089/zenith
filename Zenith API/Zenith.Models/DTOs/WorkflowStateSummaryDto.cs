using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenith.Models.DTOs
{
    public record WorkflowStateSummaryDto(Guid PublicId, string Name, int Order);
}
