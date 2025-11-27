namespace Zenith.Models.DTOs
{
    public record WorkflowStateDto(
        Guid PublicId,
        string Name,
        int Order,
        List<WorkItemDto> WorkItems);
}