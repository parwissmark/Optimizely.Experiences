using Microsoft.AspNetCore.Mvc;
using Optimizely.Experiences.Models.Experiences;
using Optimizely.Experiences.Models.ViewModels;

namespace Optimizely.Experiences.Components;

public class CampaignIntroElementViewComponent : CampaignElementViewComponent<CampaignIntroElement>
{
    protected override IViewComponentResult InvokeComponent(CampaignIntroElement currentContent)
    {
        var model = new CampaignIntroElementViewModel(currentContent)
        {
            LayoutWidthCssClass = GetLayoutWidthCssClass(),
            ColorCssClass = GetColorCssClass()
        };

        return View(model);
    }

    private string GetColorCssClass()
    {
        return GetDisplaySetting("color") switch
        {
            "green" => "campaign-intro-element--color-green",
            "yellow" => "campaign-intro-element--color-yellow",
            "dark" => "campaign-intro-element--color-dark",
            _ => string.Empty
        };
    }
}
