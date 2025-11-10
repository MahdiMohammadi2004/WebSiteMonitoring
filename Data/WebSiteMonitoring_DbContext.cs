using Microsoft.EntityFrameworkCore;
using System;
using WebSiteMonitoring.Models.MonitoriginResult;
using WebSiteMonitoring.Models.WebSite;

namespace WebSiteMonitoring.Data
{
    public class WebSiteMonitoring_DbContext : DbContext
    {
        public WebSiteMonitoring_DbContext(DbContextOptions<WebSiteMonitoring_DbContext> options) : base(options) { }

        public DbSet<Website> Websites => Set<Website>();
        public DbSet<MonitoringResult> Results => Set<MonitoringResult>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MonitoringResult>()
                .HasIndex(r => r.CheckedAt);

            modelBuilder.Entity<MonitoringResult>()
                .HasIndex(r => new { r.WebsiteId, r.CheckedAt });
        }
    }
}
