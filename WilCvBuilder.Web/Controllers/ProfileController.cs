using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WilCvBuilder.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;


namespace WilCvBuilder.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // Get method : Edit
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();
        }

        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            Institution = user.Institution,
            Qualification = user.Qualification,
            Summary = user.Summary,
            Location = user.Location,
            LinkedInUrl = user.LinkedInUrl,
            GraduationYear = user.GraduationYear,
            Skills = user.Skills,
            TargetRole = user.TargetRole,
            PhoneNumber = user.PhoneNumber,
            Slug = user.Slug,
            IsPublic = user.IsPublic
        };

        return View(model);
    }

    // Post method : Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var slug = model.Slug?.Trim().ToLowerInvariant();   // normalise first

        if (model.IsPublic && string.IsNullOrEmpty(slug))
        {
            ModelState.AddModelError(nameof(model.Slug), "A public portfolio needs a slug.");
        }

        if (!string.IsNullOrEmpty(slug) &&
            await _userManager.Users.AnyAsync(u => u.Slug == slug && u.Id != user.Id))
        {
            ModelState.AddModelError(nameof(model.Slug), "That slug is already taken.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        user.FullName = model.FullName;
        user.Institution = string.IsNullOrWhiteSpace(model.Institution) ? null : model.Institution.Trim();
        user.Qualification = string.IsNullOrWhiteSpace(model.Qualification) ? null : model.Qualification.Trim();
        user.Summary = string.IsNullOrWhiteSpace(model.Summary) ? null : model.Summary.Trim();
        user.Location = string.IsNullOrWhiteSpace(model.Location) ? null : model.Location.Trim();
        user.LinkedInUrl = string.IsNullOrWhiteSpace(model.LinkedInUrl) ? null : model.LinkedInUrl.Trim();
        user.GraduationYear = model.GraduationYear;
        user.Skills = string.IsNullOrWhiteSpace(model.Skills) ? null : model.Skills.Trim();
        user.TargetRole = model.TargetRole;
        user.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();
        user.Slug = string.IsNullOrEmpty(slug) ? null : slug;
        user.IsPublic = model.IsPublic;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            TempData["StatusMessage"] = "Profile updated.";
            return RedirectToAction(nameof(Edit));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }
}