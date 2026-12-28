using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WilCvBuilder.Web.Data;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Controllers;

[Authorize]
public class CvController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;

    public CvController(UserManager<ApplicationUser> userManager, AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    [Route("cv")]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var projects = await _context.Projects
            .AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new CvProjectItem
            {
                Title = p.Title,
                Description = p.Description,
                TechStack = p.TechStack,
                RoleName = p.RoleName,
                GitHubUrl = p.GitHubUrl,
                LiveDemoUrl = p.LiveDemoUrl
            })
            .ToListAsync();

        var model = new CvViewModel
        {
            FullName = user.FullName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            TargetRole = user.TargetRole ?? string.Empty,
            Summary = user.Summary,
            Location = user.Location,
            LinkedInUrl = user.LinkedInUrl,
            PortfolioUrl = user.IsPublic && !string.IsNullOrWhiteSpace(user.Slug)
                ? Url.Action("Index", "Portfolio", new { slug = user.Slug }, Request.Scheme)
                : null,
            GraduationYear = user.GraduationYear,
            Institution = user.Institution,
            Qualification = user.Qualification,
            SkillList = (user.Skills ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(skill => !string.IsNullOrWhiteSpace(skill))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(30)
                .ToList(),
            Projects = projects
        };

        return View(model);
    }
}