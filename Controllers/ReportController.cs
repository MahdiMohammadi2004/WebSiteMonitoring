using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSiteMonitoring.DTOs.Monitoring;
using WebSiteMonitoring.Models;
using WebSiteMonitoring.Models.WebSite;
using WebSiteMonitoring.Services;
using WebSiteMonitoring.Services.ReportService;
using WebSiteMonitoring.Services.WebsiteService;
using static WebSiteMonitoring.Models.ResultModel;

namespace WebSiteMonitoring.Controllers;

[ApiController]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly IWebsiteService _websiteService;
    private readonly IMapper _mapper;

    public ReportController(IReportService reportService, IWebsiteService websiteService , IMapper mapper)
    {
        _reportService = reportService;
        _websiteService = websiteService;
        _mapper = mapper;
    }

    [Route("Report/GetResults")]
    [HttpGet]
    public async Task<IActionResult> GetResults(int? websiteId, string? fromShamsi, string? toShamsi, string? status)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(fromShamsi) && !ConvertTo.IsValidShamsiDate(fromShamsi))
            {
                return StatusCode(400, new ApiResponse { Message = "تاریخ وارد شده نامعتبر است. فرمت: 1404/08/01", Data = null });
            }

            if (!string.IsNullOrWhiteSpace(toShamsi) && !ConvertTo.IsValidShamsiDate(toShamsi))
            {
                return StatusCode(400, new ApiResponse { Message = "تاریخ وارد شده نامعتبر است. فرمت: 1404/08/18", Data = null });
            }

            // اعتبارسنجی وضعیت — فقط وضعیت‌های معتبر
            if (!string.IsNullOrWhiteSpace(status))
            {
                var validStatuses = new[] { "Success", "HttpError", "Timeout", "DnsError", "Error" };
                if (!validStatuses.Contains(status.Trim(), StringComparer.OrdinalIgnoreCase))
                {
                    return StatusCode(400, new ApiResponse { Message = "وضعیت نامعتبر است. مقادیر مجاز: Success, HttpError, Timeout, DnsError, Error", Data = null });
                }
            }

            DateTime? fromUtc = fromShamsi?.ConvertShamsiToUtcDateTime();
            DateTime? toUtc = toShamsi?.ConvertShamsiToUtcDateTime();

            var results = await _reportService.GetResultsAsync(websiteId, fromUtc, toUtc, status);
            var dtos = _mapper.Map<List<MonitoringResultDto>>(results);

            return StatusCode(200, new ApiResponse { Message = "نتایج مانیتورینگ با موفقیت دریافت شد", Data = dtos });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد. بعدا تلاش کنید: {ex.Message}",Data = null });
        }
    }

    [Route("Report/GetUptime")]
    [HttpGet]
    public async Task<IActionResult> GetUptime(int websiteId, int days = 7)
    {
        try
        {
            var result = await _reportService.GetUptimePercentageAsync(websiteId, days);

            if (!result.Execute)
            {
                return StatusCode(404, new ApiResponse { Message = result.Message });
            }

            return StatusCode(200, new ApiResponse { Message = "درصد آپتایم با موفقیت محاسبه شد", Data = new { UptimePercentage = decimal.Parse(result.Message) }});
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد. بعدا تلاش کنید: {ex.Message}", Data = null });
        }
    }

    [Route("Report/GetHighErrorWebsites")]
    [HttpGet]
    public async Task<IActionResult> GetHighErrorWebsites(int days = 7, int minErrors = 5)
    {
        try
        {
            var data = await _reportService.GetHighErrorWebsitesAsync(days, minErrors);
            return StatusCode(200, new ApiResponse { Message = "سایت‌های پرخطا دریافت شد", Data = data });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطا: {ex.Message}" });
        }
    }
}