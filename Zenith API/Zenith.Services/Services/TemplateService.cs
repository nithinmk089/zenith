using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zenith.Data.Interfaces;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Services
{
    public class TemplateService : ITemplateService
    {
        private readonly ITemplateRepository _templateRepository;

        public TemplateService(ITemplateRepository templateRepository)
        {
            _templateRepository = templateRepository;
        }

        public async Task<IEnumerable<WorkflowTemplateDto>> GetAllTemplatesAsync()
        {
            var templates = await _templateRepository.GetAllAsync();
            return templates.Select(t => new WorkflowTemplateDto(t.Id, t.Name, t.Description));
        }
    }
}