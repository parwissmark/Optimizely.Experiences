using Microsoft.AspNetCore.Mvc;
using Optimizely.Experiences.Models.Experiences;
using Optimizely.Experiences.Models.ViewModels;

namespace Optimizely.Experiences.Components;

public class CampaignCtaElementViewComponent : CampaignElementViewComponent<CampaignCtaElement>
{
    protected override IViewComponentResult InvokeComponent(CampaignCtaElement currentContent)
    {
        var model = new CampaignCtaElementViewModel(currentContent)
        {
            LayoutWidthCssClass = GetLayoutWidthCssClass(),
            HasButton = !string.IsNullOrWhiteSpace(currentContent.ButtonText) &&
                currentContent.ButtonLink is not null &&
                !currentContent.ButtonLink.IsEmpty()
        };

        return View(model);
    }
}
