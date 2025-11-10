using Microsoft.EntityFrameworkCore;
using System;
using WebSiteMonitoring.Background;
using WebSiteMonitoring.Data;
using WebSiteMonitoring.Mapping;
using WebSiteMonitoring.Services;
using WebSiteMonitoring.Services.ReportService;
using WebSiteMonitoring.Services.WebsiteService;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "WebSiteMonitoring API", Version = "v1" });
});

builder.Services.AddDbContext<WebSiteMonitoring_DbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WebSiteMonitoringDb")));

builder.Services.AddHttpClient("MonitorClient", client =>
{
    client.Timeout = Timeout.InfiniteTimeSpan; // مهم: HttpClient خودش Timeout نداشته باشه
});
builder.Services.AddScoped<IWebsiteService, WebsiteService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddHostedService<WebsiteMonitorService>();

builder.Services.AddAutoMapper(typeof(WebsiteProfile));

var app = builder.Build();




app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
// Swagger در Development + ریدایرکت خودکار به /
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebSiteMonitoring API v1");
    c.RoutePrefix = string.Empty; // <--- این خط: Swagger در روت اصلی
});
app.UseAuthorization();

app.MapControllers();

app.Run();