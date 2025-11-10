// Services/IWebsiteService.cs
using WebSiteMonitoring.Models;
using WebSiteMonitoring.Models.WebSite;

namespace WebSiteMonitoring.Services;

public interface IWebsiteService
{
    Task<List<Website>> GetAllAsync();
    Task<Website?> GetByIdAsync(int id);
    Task<ResultModel> AddAsync(Website website);
    Task<ResultModel> UpdateAsync(Website website);
    Task<ResultModel> DeleteAsync(int id);
}