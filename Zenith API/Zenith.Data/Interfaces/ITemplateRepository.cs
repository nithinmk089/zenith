using System.Collections.Generic;
using System.Threading.Tasks;
using Zenith.Models;

namespace Zenith.Data.Interfaces
{
    public interface ITemplateRepository
    {
        Task<IEnumerable<WorkflowTemplate>> GetAllAsync();
    }
}