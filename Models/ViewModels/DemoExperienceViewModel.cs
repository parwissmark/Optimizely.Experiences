using Optimizely.Experiences.Models.Experiences;

namespace Optimizely.Experiences.Models.ViewModels;

public class DemoExperienceViewModel(DemoExperience currentPage)
{
    public DemoExperience CurrentPage { get; } = currentPage;

    public string Title => string.IsNullOrWhiteSpace(CurrentPage.MetaTitle)
        ? CurrentPage.Name
        : CurrentPage.MetaTitle;

    public string Heading => string.IsNullOrWhiteSpace(CurrentPage.Heading)
        ? CurrentPage.Name
        : CurrentPage.Heading;

    public bool HasMetaDescription => !string.IsNullOrWhiteSpace(CurrentPage.MetaDescription);
}
