using Microsoft.AspNetCore.Mvc;
using Optimizely.Experiences.Models.Experiences;
using Optimizely.Experiences.Models.ViewModels;

namespace Optimizely.Experiences.Components;

public class CampaignHeroElementViewComponent : CampaignElementViewComponent<CampaignHeroElement>
{
    protected override IViewComponentResult InvokeComponent(CampaignHeroElement currentContent)
    {
        var model = new CampaignHeroElementViewModel(currentContent)
        {
            LayoutWidthCssClass = GetLayoutWidthCssClass(),
            HasImage = !ContentReference.IsNullOrEmpty(currentContent.Image),
            HasButton = !string.IsNullOrWhiteSpace(currentContent.ButtonText) &&
                currentContent.ButtonLink is not null &&
                !currentContent.ButtonLink.IsEmpty(),
            ImageDescription = string.IsNullOrWhiteSpace(currentContent.ImageDescription)
                ? currentContent.Heading
                : currentContent.ImageDescription
        };

        return View(model);
    }
}
