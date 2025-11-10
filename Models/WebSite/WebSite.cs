namespace WebSiteMonitoring.Models.WebSite;

public class Website
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public int CheckIntervalMinutes { get; set; } = 5;
    public DateTime? LastChecked { get; set; }
    public DateTime RegisterDate { get; set; } = DateTime.UtcNow;
    public DateTime? RemoveDate { get; set; } = null;
}