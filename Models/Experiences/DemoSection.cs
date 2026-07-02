using System.ComponentModel.DataAnnotations;
using EPiServer.VisualBuilder;

namespace Optimizely.Experiences.Models.Experiences;

[ContentType(
    DisplayName = "Demo section",
    GUID = "a8212f52-5f55-404b-9dc8-3f9f03b09c91",
    Description = "A simple Visual Builder section that can contain element blocks.")]
public class DemoSection : SectionData
{
    [CultureSpecific]
    [Display(
        Name = "Section heading",
        Description = "Optional heading rendered above the section content.",
        GroupName = SystemTabNames.Content,
        Order = 10)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Intro text",
        Description = "Optional short introduction rendered above the section content.",
        GroupName = SystemTabNames.Content,
        Order = 20)]
    public virtual string IntroText { get; set; }
}
