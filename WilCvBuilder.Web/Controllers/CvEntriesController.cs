using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WilCvBuilder.Web.Data;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Controllers;

[Authorize]
public class CvEntriesController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CvEntriesController(
        AppDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var entries = await _context.CvEntries
            .AsNoTracking()
            .Where(entry => entry.UserId == userId)
            .OrderByDescending(entry => entry.StartDate)
            .ToListAsync();

        var groups = entries
            .GroupBy(entry => entry.Kind)
            .ToList();

        return View(groups);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new CvEntryViewModel
        {
            StartDate = DateTime.Today
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CvEntryViewModel model)
    {
        if (model.Kind == CvEntryKind.Certification)
        {
            model.EndDate = null;
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var entry = new CvEntry
        {
            Kind = model.Kind,
            Title = model.Title,
            Organisation = model.Organisation,
            StartDate = model.StartDate,
            EndDate = model.Kind == CvEntryKind.Certification ? null : model.EndDate,
            Description = model.Description,
            UserId = userId
        };

        _context.CvEntries.Add(entry);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entry = await FindOwnedAsync(id);
        if (entry is null)
        {
            return NotFound();
        }

        var model = new CvEntryViewModel
        {
            Kind = entry.Kind,
            Title = entry.Title,
            Organisation = entry.Organisation,
            StartDate = entry.StartDate,
            EndDate = entry.Kind == CvEntryKind.Certification ? null : entry.EndDate,
            Description = entry.Description
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CvEntryViewModel model)
    {
        var entry = await FindOwnedAsync(id);
        if (entry is null)
        {
            return NotFound();
        }

        if (model.Kind == CvEntryKind.Certification)
        {
            model.EndDate = null;
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        entry.Kind = model.Kind;
        entry.Title = model.Title;
        entry.Organisation = model.Organisation;
        entry.StartDate = model.StartDate;
        entry.EndDate = model.Kind == CvEntryKind.Certification ? null : model.EndDate;
        entry.Description = model.Description;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await FindOwnedAsync(id);
        if (entry is null)
        {
            return NotFound();
        }

        _context.CvEntries.Remove(entry);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<CvEntry?> FindOwnedAsync(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return null;
        }

        return await _context.CvEntries
            .Where(entry => entry.Id == id && entry.UserId == userId)
            .FirstOrDefaultAsync();
    }
}
