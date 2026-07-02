using EPiServer.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using Optimizely.Experiences.Models.Experiences;
using Optimizely.Experiences.Models.ViewModels;

namespace Optimizely.Experiences.Controllers;

public sealed class DemoExperienceController : PageController<DemoExperience>
{
    public IActionResult Index(DemoExperience currentPage)
    {
        return View(new DemoExperienceViewModel(currentPage));
    }
}
