// HelloWorldController.cs
using Microsoft.AspNetCore.Mvc;
namespace MvcMovie.Controllers;
public class HelloWorldController : Controller
{
    // GET: /HelloWorld/
    public IActionResult Index()
    {
        // pass data name = Zahid Hasan to the view
        ViewData["Name"] = "Zahid Hasan";
        
        return View();
    }

    // GET: /HelloWorld/Welcome/
    public IActionResult Welcome(string name, int numTimes = 1)
    {
        ViewData["Message"] = "Hello " + name;
        ViewData["NumTimes"] = numTimes;

        return View();
    }
}