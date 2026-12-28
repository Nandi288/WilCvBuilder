using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WilCvBuilder.Web.Models;
using WilCvBuilder.Web.Data;

namespace WilCvBuilder.Web.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/projects")]
public class ProjectsApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectsApiController(UserManager<ApplicationUser> userManager, AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        var list = await _context.Projects
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Id)
            .Select(p => new ProjectDto(

                p.Id,
                p.Title,
                p.TechStack,
                p.RoleName,
                p.Description,
                p.GitHubUrl,
                p.LiveDemoUrl
            ))
            .ToListAsync();

        return Ok(list);
    }


}
