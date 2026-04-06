using Microsoft.AspNetCore.Mvc;
using Paradilla_MachineProblem1.Models;

public class StudentHonorController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Index(StudentHonor honorStudent)
    {
        return View(honorStudent);
    }
}