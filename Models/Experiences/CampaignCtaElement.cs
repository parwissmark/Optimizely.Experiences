using System.ComponentModel.DataAnnotations;
using EPiServer.VisualBuilder;
using EPiServer.Web;

namespace Optimizely.Experiences.Models.Experiences;

[ContentType(
    DisplayName = "Campaign CTA element",
    GUID = "1a2e0b1d-8a03-4d61-a96d-f62858354fc6",
    Description = "A focused campaign call-to-action element for Visual Builder.",
    CompositionBehaviors = [CompositionBehavior.ElementEnabledKey])]
public class CampaignCtaElement : BlockData
{
    [CultureSpecific]
    [Required]
    [Display(
        Name = "Heading",
        Description = "Call-to-action heading.",
        GroupName = SystemTabNames.Content,
        Order = 10)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(
        Name = "Text",
        Description = "Short supporting text.",
        GroupName = SystemTabNames.Content,
        Order = 20)]
    public virtual string Text { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Button text",
        Description = "Call-to-action button text.",
        GroupName = SystemTabNames.Content,
        Order = 30)]
    public virtual string ButtonText { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Button link",
        Description = "Call-to-action button link.",
        GroupName = SystemTabNames.Content,
        Order = 40)]
    public virtual Url ButtonLink { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Supporting note",
        Description = "Optional short note below the button.",
        GroupName = SystemTabNames.Content,
        Order = 50)]
    public virtual string SupportingText { get; set; }
}
