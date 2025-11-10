using Microsoft.EntityFrameworkCore;
using WebSiteMonitoring.Data;
using WebSiteMonitoring.Models;
using WebSiteMonitoring.Models.WebSite;

namespace WebSiteMonitoring.Services.WebsiteService;

public class WebsiteService : IWebsiteService
{
    private readonly WebSiteMonitoring_DbContext _context;

    public WebsiteService(WebSiteMonitoring_DbContext context)
    {
        _context = context;
    }

    public async Task<List<Website>> GetAllAsync()
    {
        var website = await _context.Websites.Where(t => t.RemoveDate == null).ToListAsync();
        return website;
    }
        

    public async Task<Website?> GetByIdAsync(int id)
    {
        return await _context.Websites.FindAsync(id);
    }
        

    public async Task<ResultModel> AddAsync(Website website)
    {
        var HasOld = await _context.Websites.FindAsync(website.Id);
        if (HasOld != null)
        {
            return new ResultModel(false, "این سایت از قبل موجود است");
        }
        else
        {
            _context.Websites.Add(website);
            await _context.SaveChangesAsync();
            return new ResultModel(true, "سایت با موفقیت اضافه شد.");
        }

    }

    public async Task<ResultModel> UpdateAsync(Website website)
    {
        var HasOld = await _context.Websites.FindAsync(website.Id);
        if (HasOld == null)
        {
            return new ResultModel(false, "سایت یافت نشد");
        }
        else
        {
            _context.Websites.Update(website);
            await _context.SaveChangesAsync();

            return new ResultModel(true, "سایت با موفقیت ویرایش شد.");
        }

    }

    public async Task<ResultModel> DeleteAsync(int id)
    {
        var website = await _context.Websites.FindAsync(id);
        if (website == null)
        {
            return new ResultModel(false, "سایت یافت نشد.");
        }
        else
        {
            website.RemoveDate = DateTime.UtcNow;
            website.IsActive = false;
            _context.Websites.Update(website);
            await _context.SaveChangesAsync();

            return new ResultModel(true, "سایت با موفقیت حذف (غیرفعال) شد.");
        }
        
    }
}