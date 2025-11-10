namespace WebSiteMonitoring.DTOs.Website;

public class CreateWebsiteDto
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int CheckIntervalMinutes { get; set; } = 5;
}