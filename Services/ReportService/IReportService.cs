using WebSiteMonitoring.Models;
using WebSiteMonitoring.Models.MonitoriginResult;

namespace WebSiteMonitoring.Services.ReportService
{
    public interface IReportService
    {
        Task<List<MonitoringResult>> GetResultsAsync(int? websiteId, DateTime? from, DateTime? to, string? status = null);
        Task<ResultModel> GetUptimePercentageAsync(int websiteId, int days = 7);
        Task<List<object>> GetHighErrorWebsitesAsync(int days = 7, int minErrors = 5);
    }
}
