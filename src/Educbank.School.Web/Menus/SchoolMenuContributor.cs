using System.Threading.Tasks;
using Educbank.School.Localization;
using Educbank.School.Permissions;
using Educbank.School.MultiTenancy;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Users; 
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;

namespace Educbank.School.Web.Menus;

public class SchoolMenuContributor : IMenuContributor
{
    private readonly ICurrentUser _currentUser;

    public SchoolMenuContributor(ICurrentUser currentUser)   // ← DI injeta o usuário atual
    {
        _currentUser = currentUser;
    }
    
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<SchoolResource>();

        //Home
        context.Menu.AddItem(
            new ApplicationMenuItem(
                SchoolMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );

        if (_currentUser.IsAuthenticated)
        {
            context.Menu.AddItem(
                new ApplicationMenuItem(
                    name: SchoolMenus.Employee, 
                    displayName: l["Employee"],
                    url: "/Employee",
                    icon: "fa fa-user",
                    order: 2
                ));
        
            context.Menu.AddItem(
                new ApplicationMenuItem(
                    name: SchoolMenus.Subject, 
                    displayName: l["Subject"],
                    url: "/Subject",
                    icon: "fa fa-list",
                    order: 3
                ));
        
            context.Menu.AddItem(
                new ApplicationMenuItem(
                    name: SchoolMenus.Class, 
                    displayName: l["Class"],
                    url: "/Class",
                    icon: "fa fa-group",
                    order: 4
                ));
            
            context.Menu.AddItem(new ApplicationMenuItem(
                SchoolMenus.Exam,
                l["Exams"],
                url: "/Exam",
                icon: "fa fa-file",
                order: 5));
        }

        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 6;

        //Administration->Identity
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 1);
    
        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }
        
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 3);

        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 7);
        
        return Task.CompletedTask;
    }
}
