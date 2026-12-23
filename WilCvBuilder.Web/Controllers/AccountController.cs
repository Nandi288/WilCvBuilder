using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
       UserManager<ApplicationUser> userManager,
       SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    //Get method : Register
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
}

