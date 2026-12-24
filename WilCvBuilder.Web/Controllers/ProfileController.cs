using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WilCvBuilder.Web.Models;
using Microsoft.AspNetCore.Authorization;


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
            TargetRole = user.TargetRole
        };

        return View(model);
    }
}