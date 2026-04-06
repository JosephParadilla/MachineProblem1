using Microsoft.AspNetCore.Mvc;
using Paradilla_MachineProblem1.Models;

public class StudentProfileController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Index(StudentProfile student)
    {
        return View(student);
    }
}