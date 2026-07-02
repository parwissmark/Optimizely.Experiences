using EPiServer.Cms.Shell.UI.VisualBuilder.Models.DisplayTemplates;
using EPiServer.DataAbstraction;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Optimizely.Experiences.Models.Experiences;

namespace Optimizely.Experiences.Business.Initialization;

[ModuleDependency(typeof(InitializationModule))]
public class VisualBuilderDisplayTemplateInitialization : IInitializableModule
{
    public void Initialize(InitializationEngine context)
    {
        var repository = context.Services.GetInstance<IDisplayTemplateRepository>();
        var contentTypes = context.Services.GetInstance<IContentTypeRepository>();

        RegisterCampaignHeroTemplate(repository, contentTypes);
        RegisterCampaignIntroTemplate(repository, contentTypes);
        RegisterCampaignCtaTemplate(repository, contentTypes);
        RegisterCampaignCardTemplate(repository, contentTypes);
    }

    private static void RegisterCampaignHeroTemplate(IDisplayTemplateRepository repository, IContentTypeRepository contentTypes)
    {
        var contentType = contentTypes.Load(typeof(CampaignHeroElement));
        
        var template = GetWritableTemplate(repository, "campaignherodefault");
        template.Name = "Default campaign hero";
        template.ContentTypeID = contentType.ID;
        template.NodeType = null;
        template.IsDefault = true;
        template.Settings.Clear();

        AddLayoutWidthSetting(template);

        repository.Save(template);
    }

    private static void RegisterCampaignIntroTemplate(IDisplayTemplateRepository repository, IContentTypeRepository contentTypes)
    {
        var introContentType = contentTypes.Load(typeof(CampaignIntroElement));
        var template = GetWritableTemplate(repository, "campaignintrodefault");
        template.Name = "Default campaign intro";
        template.ContentTypeID = introContentType.ID;
        template.NodeType = null;
        template.IsDefault = true;
        template.Settings.Clear();

        AddLayoutWidthSetting(template);

        template.Settings.Add(new DisplaySetting
        {
            Key = "color",
            Name = "Color",
            Editor = "select",
            Choices =
            {
                new DisplaySettingChoice { Key = "default", Name = "Default" },
                new DisplaySettingChoice { Key = "green", Name = "Green" },
                new DisplaySettingChoice { Key = "yellow", Name = "Yellow" },
                new DisplaySettingChoice { Key = "dark", Name = "Dark" }
            }
        });

        repository.Save(template);
    }

    private static void RegisterCampaignCtaTemplate(IDisplayTemplateRepository repository, IContentTypeRepository contentTypes)
    {
        var contentType = contentTypes.Load(typeof(CampaignCtaElement));
        var template = GetWritableTemplate(repository, "campaignctadefault");
        template.Name = "Default campaign CTA";
        template.ContentTypeID = contentType.ID;
        template.NodeType = null;
        template.IsDefault = true;
        template.Settings.Clear();

        AddLayoutWidthSetting(template);

        repository.Save(template);
    }

    private static void RegisterCampaignCardTemplate(IDisplayTemplateRepository repository, IContentTypeRepository contentTypes)
    {
        var contentType = contentTypes.Load(typeof(CampaignCardElement));
        var template = GetWritableTemplate(repository, "campaigncarddefault");
        template.Name = "Default campaign card";
        template.ContentTypeID = contentType.ID;
        template.NodeType = null;
        template.IsDefault = true;
        template.Settings.Clear();

        AddLayoutWidthSetting(template);

        repository.Save(template);
    }

    private static void AddLayoutWidthSetting(DisplayTemplate template)
    {
        template.Settings.Add(new DisplaySetting
        {
            Key = "layoutWidth",
            Name = "Width",
            Editor = "select",
            Choices =
            {
                new DisplaySettingChoice { Key = "full", Name = "Full width" },
                new DisplaySettingChoice { Key = "half", Name = "1/2 width" },
                new DisplaySettingChoice { Key = "third", Name = "1/3 width" },
                new DisplaySettingChoice { Key = "twothirds", Name = "2/3 width" },
                new DisplaySettingChoice { Key = "quarter", Name = "1/4 width" },
                new DisplaySettingChoice { Key = "threequarters", Name = "3/4 width" }
            }
        });
    }

    private static DisplayTemplate GetWritableTemplate(IDisplayTemplateRepository repository, string key)
    {
        return repository.Load(key)?.CreateWritableClone() ?? new DisplayTemplate { Key = key };
    }

    public void Uninitialize(InitializationEngine context)
    {
    }
}
