using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenith.Models.DTOs
{
    public record CreateWorkflowStateDto([Required] string Name);
}
