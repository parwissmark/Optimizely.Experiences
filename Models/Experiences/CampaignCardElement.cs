using System.ComponentModel.DataAnnotations;
using EPiServer.VisualBuilder;
using EPiServer.Web;

namespace Optimizely.Experiences.Models.Experiences;

[ContentType(
    DisplayName = "Campaign card element",
    GUID = "7e149124-9abc-4a4a-8ba5-dff0f8310291",
    Description = "A reusable campaign card element for Visual Builder.",
    CompositionBehaviors = [CompositionBehavior.ElementEnabledKey])]
public class CampaignCardElement : BlockData
{
    [CultureSpecific]
    [UIHint(UIHint.Image)]
    [Display(
        Name = "Image",
        Description = "Card image.",
        GroupName = SystemTabNames.Content,
        Order = 10)]
    public virtual ContentReference Image { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(
        Name = "Image description",
        Description = "Alternative text for the card image.",
        GroupName = SystemTabNames.Content,
        Order = 20)]
    public virtual string ImageDescription { get; set; }

    [CultureSpecific]
    [Required]
    [Display(
        Name = "Heading",
        Description = "Card heading.",
        GroupName = SystemTabNames.Content,
        Order = 30)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(
        Name = "Text",
        Description = "Card body text.",
        GroupName = SystemTabNames.Content,
        Order = 40)]
    public virtual string Text { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Link text",
        Description = "Optional card link text.",
        GroupName = SystemTabNames.Content,
        Order = 50)]
    public virtual string LinkText { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Link",
        Description = "Optional card link.",
        GroupName = SystemTabNames.Content,
        Order = 60)]
    public virtual Url Link { get; set; }
}
