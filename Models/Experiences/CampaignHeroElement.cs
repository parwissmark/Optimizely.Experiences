using System.ComponentModel.DataAnnotations;
using EPiServer.VisualBuilder;
using EPiServer.Web;

namespace Optimizely.Experiences.Models.Experiences;

[ContentType(
    DisplayName = "Campaign hero element",
    GUID = "ca6af03b-0961-44ce-b2b4-d28a0f2340c2",
    Description = "A campaign hero element for Visual Builder.",
    CompositionBehaviors = [CompositionBehavior.ElementEnabledKey])]
public class CampaignHeroElement : BlockData
{
    [CultureSpecific]
    [Display(
        Name = "Kicker",
        Description = "Small text displayed above the heading.",
        GroupName = SystemTabNames.Content,
        Order = 10)]
    public virtual string Kicker { get; set; }

    [CultureSpecific]
    [Required]
    [Display(
        Name = "Heading",
        Description = "Main campaign heading.",
        GroupName = SystemTabNames.Content,
        Order = 20)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(
        Name = "Text",
        Description = "Short campaign body text.",
        GroupName = SystemTabNames.Content,
        Order = 30)]
    public virtual string Text { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Image)]
    [Display(
        Name = "Image",
        Description = "Campaign hero image.",
        GroupName = SystemTabNames.Content,
        Order = 40)]
    public virtual ContentReference Image { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(
        Name = "Image description",
        Description = "Alternative text for the campaign hero image.",
        GroupName = SystemTabNames.Content,
        Order = 50)]
    public virtual string ImageDescription { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Button text",
        Description = "Primary call-to-action text.",
        GroupName = SystemTabNames.Content,
        Order = 60)]
    public virtual string ButtonText { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Button link",
        Description = "Primary call-to-action link.",
        GroupName = SystemTabNames.Content,
        Order = 70)]
    public virtual Url ButtonLink { get; set; }
}
