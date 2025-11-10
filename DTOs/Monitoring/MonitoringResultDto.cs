namespace WebSiteMonitoring.DTOs.Monitoring;

public class MonitoringResultDto
{
    public long Id { get; set; }
    public string WebsiteName { get; set; } = string.Empty;
    public string CheckedAtShamsi { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int ResponseTimeMs { get; set; }
    public int? HttpStatusCode { get; set; }
    public string? ErrorMessage { get; set; }
}