namespace WeCare.CoreLib.Models
{
    public class ServiceCategory
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Icon { get; set; }
        public List<string> Services { get; set; } = new();
        public required string Description { get; set; }
    }
}