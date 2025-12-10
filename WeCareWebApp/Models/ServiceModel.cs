namespace WeCareWebApp.Models
{
    public class ServiceModel
  {
        public int Id { get; set; }
   public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
   public string DetailedDescription { get; set; } = string.Empty;
    public string IconClass { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new List<string>();
    }
}