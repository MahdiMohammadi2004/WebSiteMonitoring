using AutoMapper;
using WebSiteMonitoring.DTOs.Monitoring;
using WebSiteMonitoring.DTOs.Website;
using WebSiteMonitoring.Models.MonitoriginResult;
using WebSiteMonitoring.Models.WebSite;
using WebSiteMonitoring.Services;

namespace WebSiteMonitoring.Mapping;

public class WebsiteProfile : Profile
{
    public WebsiteProfile()
    {
        CreateMap<Website, WebsiteDto>();

        CreateMap<MonitoringResult, MonitoringResultDto>()
            .ForMember(dest => dest.WebsiteName, opt => opt.MapFrom(src => src.Website.Name))
            .ForMember(dest => dest.CheckedAtShamsi, opt => opt.MapFrom(src => src.CheckedAt.ToShamsiWithTime()));
    }
}