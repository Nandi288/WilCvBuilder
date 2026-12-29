using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
    public DbSet<Project> Projects { get; set; }
    public DbSet<CvEntry> CvEntries => Set<CvEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);   // must stay first: keeps Identity's tables

        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.Slug)
            .IsUnique();

        builder.Entity<Project>()
         .HasIndex(p => new { p.UserId, p.GitHubUrl })
        .IsUnique()
        .HasFilter("[GitHubUrl] IS NOT NULL");
    }



}