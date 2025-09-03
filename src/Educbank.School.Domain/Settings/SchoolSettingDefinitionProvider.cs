using Volo.Abp.Settings;

namespace Educbank.School.Settings;

public class SchoolSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(SchoolSettings.MySetting1));
    }
}
