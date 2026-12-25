using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WilCvBuilder.Web.Data;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Controllers;

[AllowAnonymous]
public class PortfolioController : Controller
{
    private static readonly Regex SlugPattern = new(@"\A[a-z0-9-]{1,40}\z", RegexOptions.CultureInvariant);
    private readonly AppDbContext _context;

    public PortfolioController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Route("p/{slug}")]
    public async Task<IActionResult> Index(string? slug)
    {
        if (slug is null || !SlugPattern.IsMatch(slug))
        {
            return NotFound();
        }

        var model = await _context.Users
            .AsNoTracking()
            .Where(user => user.Slug == slug && user.IsPublic)
            .Select(user => new PortfolioViewModel
            {
                FullName = user.FullName,
                Institution = user.Institution,
                Qualification = user.Qualification,
                TargetRole = user.TargetRole
            })
            .SingleOrDefaultAsync();

        if (model is null)
        {
            return NotFound();
        }

        model.Projects = await _context.Projects
            .AsNoTracking()
            .Where(project => project.User.Slug == slug && project.User.IsPublic)
            .OrderByDescending(project => project.CreatedAt)
            .Select(project => new PortfolioProjectItem
            {
                Title = project.Title,
                Description = project.Description,
                TechStack = project.TechStack,
                RoleName = project.RoleName,
                GitHubUrl = project.GitHubUrl,
                LiveDemoUrl = project.LiveDemoUrl
            })
            .ToListAsync();

        return View(model);
    }
}
