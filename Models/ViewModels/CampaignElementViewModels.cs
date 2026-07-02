using Optimizely.Experiences.Models.Experiences;

namespace Optimizely.Experiences.Models.ViewModels;

public abstract class CampaignElementViewModel<T>(T currentContent)
{
    public T CurrentContent { get; } = currentContent;

    public string LayoutWidthCssClass { get; set; } = "experience-element--width-full";
}

public class CampaignHeroElementViewModel(CampaignHeroElement currentContent)
    : CampaignElementViewModel<CampaignHeroElement>(currentContent)
{
    public bool HasImage { get; set; }

    public bool HasButton { get; set; }

    public string ImageDescription { get; set; } = string.Empty;
}

public class CampaignIntroElementViewModel(CampaignIntroElement currentContent)
    : CampaignElementViewModel<CampaignIntroElement>(currentContent)
{
    public string ColorCssClass { get; set; } = string.Empty;
}

public class CampaignCtaElementViewModel(CampaignCtaElement currentContent)
    : CampaignElementViewModel<CampaignCtaElement>(currentContent)
{
    public bool HasButton { get; set; }

    public bool HasAction => HasButton || !string.IsNullOrWhiteSpace(CurrentContent.SupportingText);
}

public class CampaignCardElementViewModel(CampaignCardElement currentContent)
    : CampaignElementViewModel<CampaignCardElement>(currentContent)
{
    public bool HasImage { get; set; }

    public bool HasLink { get; set; }

    public string ImageDescription { get; set; } = string.Empty;
}
