using Microsoft.AspNetCore.Mvc;

namespace MCV_New.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}