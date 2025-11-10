using WebSiteMonitoring.Models.WebSite;

namespace WebSiteMonitoring.Models.MonitoriginResult
{
    public class MonitoringResult
    {
        public long Id { get; set; }
        public int WebsiteId { get; set; }
        public Website Website { get; set; } = null!;
        public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = null!;
        public int ResponseTimeMs { get; set; }
        public int? HttpStatusCode { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
