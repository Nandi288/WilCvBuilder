using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using WilCvBuilder.Web.Data;
using WilCvBuilder.Web.Models;
using WilCvBuilder.Web.Services;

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

        var entries = await _context.CvEntries
            .AsNoTracking()
            .Where(entry => entry.UserId == user.Id)
            .OrderByDescending(entry => entry.StartDate)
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
            SkillList = SkillParser.Parse(user.Skills),
            Projects = projects,
            Experience = entries
                .Where(entry => entry.Kind == CvEntryKind.Experience)
                .Select(entry => new CvEntryItem
                {
                    Title = entry.Title,
                    Organisation = entry.Organisation,
                    Dates = CvDateFormatter.Range(entry.StartDate, entry.EndDate),
                    Description = entry.Description
                })
                .ToList(),
            Certifications = entries
                .Where(entry => entry.Kind == CvEntryKind.Certification)
                .Select(entry => new CvEntryItem
                {
                    Title = entry.Title,
                    Organisation = entry.Organisation,
                    Dates = entry.StartDate.ToString("MMM yyyy", System.Globalization.CultureInfo.InvariantCulture),
                    Description = entry.Description
                })
                .ToList()
        };

        if (!string.IsNullOrEmpty(model.PortfolioUrl))
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(model.PortfolioUrl, QRCodeGenerator.ECCLevel.Q);
            var svgQRCode = new SvgQRCode(qrCodeData);
            model.QrSvg = svgQRCode.GetGraphic(5);
        }

        return View(model);
    }
}