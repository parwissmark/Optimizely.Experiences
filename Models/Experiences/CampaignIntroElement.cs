using System.ComponentModel.DataAnnotations;
using EPiServer.VisualBuilder;
using EPiServer.Web;

namespace Optimizely.Experiences.Models.Experiences;

[ContentType(
    DisplayName = "Campaign intro element",
    GUID = "d0139cc8-f9ca-45e1-bbb8-3cd30ff1e980",
    Description = "A heading and preamble element for Visual Builder.",
    CompositionBehaviors = [CompositionBehavior.ElementEnabledKey])]
[ImageUrl("~/gfx/page-type-thumbnail.png")]
public class CampaignIntroElement : BlockData
{
    [CultureSpecific]
    [Required]
    [Display(
        Name = "Heading",
        Description = "Intro heading.",
        GroupName = SystemTabNames.Content,
        Order = 10)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(
        Name = "Preamble",
        Description = "Short intro preamble.",
        GroupName = SystemTabNames.Content,
        Order = 20)]
    public virtual string Preamble { get; set; }
}
