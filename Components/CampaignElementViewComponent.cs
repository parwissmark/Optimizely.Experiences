using EPiServer.Web.Mvc;
using EPiServer.Web.Mvc.TagHelpers.Experience.Internal;

namespace Optimizely.Experiences.Components;

public abstract class CampaignElementViewComponent<TContent> : BlockComponent<TContent>
    where TContent : BlockData
{
    protected string GetLayoutWidthCssClass()
    {
        return GetDisplaySetting("layoutWidth") switch
        {
            "half" => "experience-element--width-half",
            "third" => "experience-element--width-third",
            "twothirds" => "experience-element--width-two-thirds",
            "quarter" => "experience-element--width-quarter",
            "threequarters" => "experience-element--width-three-quarters",
            _ => "experience-element--width-full"
        };
    }

    protected string GetDisplaySetting(string key)
    {
        ViewData.TryGetCompositionRenderingNode(out var node);

        if (node?.DisplaySettings != null &&
            node.DisplaySettings.TryGetValue(key, out var selectedValue) &&
            !string.IsNullOrWhiteSpace(selectedValue))
        {
            return selectedValue;
        }

        return string.Empty;
    }
}
