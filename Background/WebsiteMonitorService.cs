// Background/WebsiteMonitorService.cs
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;
using WebSiteMonitoring.Data;
using WebSiteMonitoring.Models.MonitoriginResult;
using WebSiteMonitoring.Models.WebSite;
using WebSiteMonitoring.Services;

namespace WebSiteMonitoring.Background;

public class WebsiteMonitorService : IHostedService, IDisposable
{
    private Timer? _timer;
    private readonly IServiceProvider _serviceProvider;
    private readonly IHttpClientFactory _httpClientFactory;

    public WebsiteMonitorService(IServiceProvider serviceProvider, IHttpClientFactory httpClientFactory)
    {
        _serviceProvider = serviceProvider;
        _httpClientFactory = httpClientFactory;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        // هر ۱ دقیقه یکبار اجرا می‌شه
        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(15));
        return Task.CompletedTask;
    }

    private async void DoWork(object? state)
    {
        using var scope = _serviceProvider.CreateScope();
        var websiteService = scope.ServiceProvider.GetRequiredService<IWebsiteService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<WebSiteMonitoring_DbContext>();

        var activeSites = await websiteService.GetAllAsync();
        var now = DateTime.UtcNow;
        var tasks = new List<Task<(Website site, MonitoringResult result)>>();

        foreach (var site in activeSites)
        {
            // زمان آخرین چک
            var lastChecked = site.LastChecked ?? now.AddHours(-1); // اگر null بود، فرض کن قبلاً چک شده
            var minutesSinceLastCheck = (now - lastChecked).TotalMinutes;

            // آیا نوبت چک کردن رسیده؟
            if (minutesSinceLastCheck >= site.CheckIntervalMinutes)
            {
                tasks.Add(Task.Run(async () =>
                {
                    using var client = _httpClientFactory.CreateClient("MonitorClient");
                    var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                    var result = await CheckWebsite(client, site, cts.Token);
                    return (site, result);
                }));
            }
        }

        if (tasks.Any())
        {
            var results = await Task.WhenAll(tasks);
            foreach (var (site, result) in results)
            {
                dbContext.Results.Add(result);
                site.LastChecked = now; // آپدیت زمان آخرین چک
            }
            await dbContext.SaveChangesAsync();
        }
    }

    private static async Task<MonitoringResult> CheckWebsite(HttpClient client, Website site, CancellationToken cancellationToken)
    {
        var result = new MonitoringResult { WebsiteId = site.Id };
        try
        {
            var watch = Stopwatch.StartNew();
            var response = await client.GetAsync(site.Url, cancellationToken);
            watch.Stop();

            result.Status = response.IsSuccessStatusCode ? "Success" : "HttpError";
            result.ResponseTimeMs = (int)watch.ElapsedMilliseconds;
            result.HttpStatusCode = (int)response.StatusCode;
        }
        catch (TaskCanceledException)
        {
            result.Status = "Timeout";
            result.ResponseTimeMs = 15000;
        }
        catch (HttpRequestException ex) when (ex.InnerException is System.Net.Sockets.SocketException)
        {
            result.Status = "DnsError";
            result.ErrorMessage = "DNS resolution failed";
        }
        catch (Exception ex)
        {
            result.Status = "Error";
            result.ErrorMessage = ex.Message;
        }

        result.CheckedAt = DateTime.UtcNow;
        return result;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}