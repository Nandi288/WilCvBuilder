using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WilCvBuilder.Web.Data;
using WilCvBuilder.Web.Models;
using WilCvBuilder.Web.Services;

namespace WilCvBuilder.Web.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IGitHubService _gitHubService;

    public ProjectsController(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IGitHubService gitHubService)
    {
        _context = context;
        _userManager = userManager;
        _gitHubService = gitHubService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var projects = await _context.Projects
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var project = new Project
        {
            Title = model.Title,
            Description = model.Description,
            TechStack = model.TechStack,
            GitHubUrl = model.GitHubUrl,
            LiveDemoUrl = model.LiveDemoUrl,
            RoleName = model.RoleName,
            UserId = userId
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if (project is null)
        {
            return NotFound();
        }

        var model = new ProjectViewModel
        {
            Title = project.Title,
            Description = project.Description,
            TechStack = project.TechStack,
            GitHubUrl = project.GitHubUrl,
            LiveDemoUrl = project.LiveDemoUrl,
            RoleName = project.RoleName
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectViewModel model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if (project is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        project.Title = model.Title;
        project.Description = model.Description;
        project.TechStack = model.TechStack;
        project.GitHubUrl = model.GitHubUrl;
        project.LiveDemoUrl = model.LiveDemoUrl;
        project.RoleName = model.RoleName;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if (project is null)
        {
            return NotFound();
        }

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Import() => View(new ImportViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(ImportViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var repos = await _gitHubService.GetPublicReposAsync(model.Username);
        if (repos is null)
        {
            // One vague message: unknown user, rate limit and network error look the same
            ModelState.AddModelError(string.Empty, "Could not load repositories for that username.");
            return View(model);
        }

        return View("ImportList", new ImportListViewModel
        {
            Username = model.Username,
            Repos = repos
        });

    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportSelected(string username, List<string> selectedNames)
    {
        // 1. userId from the cookie (Challenge() if null)
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        // 2. if nothing was selected, redirect back to Import
        if (selectedNames is null || selectedNames.Count == 0)
        {
            TempData["StatusMessage"] = "No repositories were selected.";
            return RedirectToAction(nameof(Import));
        }

        // 3. re-fetch the repos from GitHub with the service (null? -> redirect to Import)
        var repos = await _gitHubService.GetPublicReposAsync(username);
        if (repos is null)
        {
            TempData["StatusMessage"] = "Could not load repositories for that username.";
            return RedirectToAction(nameof(Import));
        }

        // 4. keep only repos whose Name is in selectedNames
        var selectedSet = selectedNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var matchingRepos = repos
            .Where(r => selectedSet.Contains(r.Name))
            .ToList();

        // 5. load this user's existing GitHubUrls (Where UserId == userId) into a HashSet
        var existingUrls = (await _context.Projects
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.GitHubUrl != null)
            .Select(p => p.GitHubUrl!)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // 6. for each repo not already imported (max 30): create a Project
        var toImport = matchingRepos
            .Where(r => !existingUrls.Contains(r.HtmlUrl))
            .Take(30);

        var addedCount = 0;
        foreach (var repo in toImport)
        {
            var description = string.IsNullOrWhiteSpace(repo.Description)
                ? "Imported from GitHub."
                : repo.Description.Length > 1000
                    ? repo.Description[..1000]
                    : repo.Description;

            _context.Projects.Add(new Project
            {
                UserId = userId,
                Title = repo.Name.Length > 100 ? repo.Name[..100] : repo.Name,
                Description = description,
                TechStack = string.IsNullOrWhiteSpace(repo.Language) ? "Not specified" : repo.Language,
                RoleName = "Developer",
                GitHubUrl = repo.HtmlUrl
            });

            addedCount++;
        }

        // 7. SaveChangesAsync once, then RedirectToAction(nameof(Index))
        if (addedCount > 0)
        {
            await _context.SaveChangesAsync();
        }

        TempData["StatusMessage"] = addedCount == 1
            ? "1 project imported from GitHub."
            : $"{addedCount} projects imported from GitHub.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Widget() => View();


}



