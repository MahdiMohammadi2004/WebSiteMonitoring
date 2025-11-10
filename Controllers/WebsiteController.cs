using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebSiteMonitoring.DTOs.Website;
using WebSiteMonitoring.Models;
using WebSiteMonitoring.Models.WebSite;
using WebSiteMonitoring.Services;
using WebSiteMonitoring.Services.WebsiteService;
using static WebSiteMonitoring.Models.ResultModel;

namespace WebSiteMonitoring.Controllers;

[ApiController]
public class WebsiteController : ControllerBase
{
    private readonly IWebsiteService _webSiteService;
    private readonly IMapper _mapper;

    public WebsiteController(IWebsiteService webSiteService, IMapper mapper)
    {
        _webSiteService = webSiteService;
        _mapper = mapper;
    }
    [Route("Website/GetAllWebsite")]
    [HttpGet]
    public async Task<IActionResult> GetAllWebsite()
    {
        try
        {
            var websites = await _webSiteService.GetAllAsync();
            var dtos = _mapper.Map<List<WebsiteDto>>(websites);
            return StatusCode(200, new ApiResponse { Message = "لیست سایت ها با موفقیت دریافت شد" , Data = dtos });
        }
        
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد . بعدا تلاش کنید: {ex.Message}", Data = null });
        }
    }


    [Route("Website/GetWebsiteById")]
    [HttpGet]
    public async Task<IActionResult> GetWebsiteById(int id)
    {
        try
        {
            var website = await _webSiteService.GetByIdAsync(id);
            if (website == null)
            {
                return StatusCode(404, new ApiResponse { Message = "سایت یافت نشد." });
            }
            return StatusCode(200, new ApiResponse { Message = "سایت مورد نظر با موفقیت دریافت شد" , Data = _mapper.Map<WebsiteDto>(website) });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد . بعدا تلاش کنید: {ex.Message}", Data = null });
        }
    }
    [Route("Website/CreateWebsite")]
    [HttpPost]
    public async Task<IActionResult> CreateWebsite([FromBody] CreateWebsiteDto dto)
    {
        try
        {
            if (dto.Name.ThisIsNullOrWhiteSpace() || dto.Url.ThisIsNullOrWhiteSpace())
            {
                return StatusCode(400, new ApiResponse { Message = "نام و آدرس الزامی است.", Data = null });
            }
                
            var cleanName = dto.Name.FixPersianChars();
            var cleanUrl = dto.Url.Trim();

   
            var website = new Website
            {
                Name = cleanName,
                Url = cleanUrl,
                IsActive = true,
                CheckIntervalMinutes = dto.CheckIntervalMinutes,
                RegisterDate = DateTime.UtcNow
            };

            var result = await _webSiteService.AddAsync(website);
            return StatusCode(result.Execute ? 200 : 400, new ApiResponse { Message = result.Message, Data = result.Execute ? _mapper.Map<WebsiteDto>(website) : null });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد . بعدا تلاش کنید: {ex.Message}", Data = null });
        }
    }
    [Route("Website/UpdateWebsite")]
    [HttpPut]
    public async Task<IActionResult> UpdateWebsite([FromBody] UpdateWebsiteDto dto)
    {
        try
        {
            if (dto.Name.ThisIsNullOrWhiteSpace() || dto.Url.ThisIsNullOrWhiteSpace())
            {
                return StatusCode(400, new ApiResponse { Message = "نام و آدرس الزامی است.", Data = null });
            }
                
            var existing = await _webSiteService.GetByIdAsync(dto.Id);
            if (existing == null)
            {
                return StatusCode(404, new ApiResponse { Message = "سایت یافت نشد.", Data = null });
            }
                
            var cleanName = dto.Name.FixPersianChars();
            var cleanUrl = dto.Url.Trim();


            existing.Name = cleanName;
            existing.Url = cleanUrl;
            existing.IsActive = dto.IsActive;
            existing.CheckIntervalMinutes = dto.CheckIntervalMinutes;

            var result = await _webSiteService.UpdateAsync(existing);
            return StatusCode(result.Execute ? 200 : 400, new ApiResponse { Message = result.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد . بعدا تلاش کنید: {ex.Message}", Data = null });
        }
    }
    [Route("Website/RemoveWebsite")]
    [HttpDelete]
    public async Task<IActionResult> RemoveWebsite(int id)
    {
        try
        {
            var result = await _webSiteService.DeleteAsync(id);
            return StatusCode(result.Execute ? 200 : 400, new ApiResponse { Message = result.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse { Message = $"خطایی در سرور رخ داد . بعدا تلاش کنید: {ex.Message}", Data = null });
        }
    }
}