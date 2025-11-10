using Microsoft.EntityFrameworkCore;
using WebSiteMonitoring.Data;
using WebSiteMonitoring.Models;
using WebSiteMonitoring.Models.MonitoriginResult;

namespace WebSiteMonitoring.Services.ReportService;

public class ReportService : IReportService
{
    private readonly WebSiteMonitoring_DbContext _context;

    public ReportService(WebSiteMonitoring_DbContext context)
    {
        _context = context;
    }

    public async Task<List<MonitoringResult>> GetResultsAsync(int? websiteId, DateTime? from, DateTime? to, string? status = null)
    {
        var query = _context.Results.AsQueryable();
        
        if (websiteId.HasValue)
            query = query.Where(r => r.WebsiteId == websiteId.Value);

        if (from.HasValue)
            query = query.Where(r => r.CheckedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(r => r.CheckedAt <= to.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status.Trim());

        return await query
            .Include(r => r.Website)
            .OrderByDescending(r => r.CheckedAt)
            .ToListAsync();
    }

    public async Task<ResultModel> GetUptimePercentageAsync(int websiteId, int days = 7)
    {
        // چک کن سایت وجود داره؟
        var websiteExists = await _context.Websites.AnyAsync(w => w.Id == websiteId && w.IsActive);
        if (!websiteExists)
        {
            return new ResultModel(false, "سایت یافت نشد یا غیرفعال است.");

        }

        var from = DateTime.UtcNow.AddDays(-days);

        var total = await _context.Results
            .Where(r => r.WebsiteId == websiteId && r.CheckedAt >= from)
            .CountAsync();

        if (total == 0)
        {
            return new ResultModel(true, "100.00"); // هیچ پایشی نبوده

        }

        var success = await _context.Results
            .Where(r => r.WebsiteId == websiteId && r.CheckedAt >= from && r.Status == "Success")
            .CountAsync();

        var uptime = Math.Round((decimal)success / total * 100, 2);
        return new ResultModel(true, uptime.ToString("F2"));
    }

    public async Task<List<object>> GetHighErrorWebsitesAsync(int days = 7, int minErrors = 5)
    {
        var from = DateTime.UtcNow.AddDays(-days);
        var highErrors = await _context.Results
            .Where(r => r.CheckedAt >= from && r.Status != "Success")
            .GroupBy(r => r.WebsiteId)
            .Where(g => g.Count() >= minErrors)
            .Select(g => new
            {
                WebsiteId = g.Key,
                WebsiteName = g.First().Website.Name,
                ErrorCount = g.Count(),
                LastError = g.Max(r => r.CheckedAt)
            })
            .OrderByDescending(x => x.ErrorCount)
            .ToListAsync();

        return highErrors.Cast<object>().ToList();
    }
}