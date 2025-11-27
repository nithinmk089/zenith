using System.Collections.Generic;
using System.Threading.Tasks;
using Zenith.Models.DTOs;

namespace Zenith.Services.Interfaces
{
    public interface ITemplateService
    {
        Task<IEnumerable<WorkflowTemplateDto>> GetAllTemplatesAsync();
    }
}