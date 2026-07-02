using Microsoft.AspNetCore.Mvc;
using Optimizely.Experiences.Models.Experiences;
using Optimizely.Experiences.Models.ViewModels;

namespace Optimizely.Experiences.Components;

public class CampaignCardElementViewComponent : CampaignElementViewComponent<CampaignCardElement>
{
    protected override IViewComponentResult InvokeComponent(CampaignCardElement currentContent)
    {
        var model = new CampaignCardElementViewModel(currentContent)
        {
            LayoutWidthCssClass = GetLayoutWidthCssClass(),
            HasImage = !ContentReference.IsNullOrEmpty(currentContent.Image),
            HasLink = !string.IsNullOrWhiteSpace(currentContent.LinkText) &&
                currentContent.Link is not null &&
                !currentContent.Link.IsEmpty(),
            ImageDescription = string.IsNullOrWhiteSpace(currentContent.ImageDescription)
                ? currentContent.Heading
                : currentContent.ImageDescription
        };

        return View(model);
    }
}
