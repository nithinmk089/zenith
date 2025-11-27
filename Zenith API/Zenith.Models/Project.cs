namespace Zenith.Models
{
    public class Project : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public long OwnerUserId { get; set; }
    }
}