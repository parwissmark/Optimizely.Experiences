using System.ComponentModel.DataAnnotations;
using EPiServer.VisualBuilder;

namespace Optimizely.Experiences.Models.Experiences;

[ContentType(
    DisplayName = "Demo experience page",
    GUID = "4fbf7e14-f94d-4fd1-b59f-b7c2e6a711a4",
    Description = "Example Visual Builder experience page.")]
public class DemoExperience : ExperienceData
{
    [CultureSpecific]
    [Display(
        Name = "Heading",
        Description = "Main heading for the experience page.",
        GroupName = SystemTabNames.Content,
        Order = 10)]
    public virtual string Heading { get; set; }
    
    [CultureSpecific]
    [Display(
        Name = "Meta title",
        Description = "Optional browser title. Falls back to the page name if empty.",
        GroupName = SystemTabNames.Content,
        Order = 20)]
    public virtual string MetaTitle { get; set; }

    [CultureSpecific]
    [Display(
        Name = "Meta description",
        Description = "Optional meta description for search engines.",
        GroupName = SystemTabNames.Content,
        Order = 30)]
    public virtual string MetaDescription { get; set; }
}
