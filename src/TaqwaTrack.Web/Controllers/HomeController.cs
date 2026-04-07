using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TaqwaTrack.Domain.Identity;
using TaqwaTrack.Web.Models;

namespace TaqwaTrack.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["DisplayName"] = User.FindFirst(CustomClaimTypes.FullName)?.Value;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
