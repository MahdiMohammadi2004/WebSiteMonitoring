namespace WebSiteMonitoring.DTOs.Website;

public class UpdateWebsiteDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int CheckIntervalMinutes { get; set; } = 5;
}
