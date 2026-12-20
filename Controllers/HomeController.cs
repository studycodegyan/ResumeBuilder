using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ResumeBuilder.Models;

namespace ResumeBuilder.Controllers;

public class HomeController : Controller
{
    private static readonly string[] Templates = ["modern", "classic", "minimal"];

    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Create(string template = "modern")
    {
        if (!Templates.Contains(template, StringComparer.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        return View(CreateSampleResume(template.ToLowerInvariant()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ResumeViewModel resume)
    {
        if (!Templates.Contains(resume.Template, StringComparer.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(resume.Template), "Please choose a valid resume design.");
        }

        if (!ModelState.IsValid)
        {
            return View(resume);
        }

        resume.Template = resume.Template.ToLowerInvariant();
        return View("Preview", resume);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static ResumeViewModel CreateSampleResume(string template)
    {
        return new ResumeViewModel
        {
            Template = template,
            FullName = "Jordan Davis",
            JobTitle = "Senior Product Designer",
            Email = "jordan.davis@example.com",
            Phone = "+1 (555) 234-5678",
            Location = "Toronto, Canada",
            Website = "https://jordandavis.design",
            LinkedIn = "https://linkedin.com/in/jordandavis",
            Summary = "Product designer with 7+ years of experience turning complex problems into clear, accessible digital experiences. Skilled at leading discovery, prototyping, and cross-functional delivery for customer-focused products.",
            Skills = "Product Design, UX Research, Figma, Prototyping, Accessibility, Design Systems",
            Experience = "Senior Product Designer | Northstar Labs | 2021–Present\nLed the redesign of a core analytics product, improving task completion by 35%.\nMentored four designers and introduced a reusable design system.\n\nProduct Designer | Brightline Studio | 2018–2021\nCreated accessible digital experiences for fintech and healthcare clients.\nRan customer interviews and usability tests that shaped product strategy.",
            Education = "B.Des. in Interaction Design | Ontario College of Art & Design | 2018"
        };
    }
}
