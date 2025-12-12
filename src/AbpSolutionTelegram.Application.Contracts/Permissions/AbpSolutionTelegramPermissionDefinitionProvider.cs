using AbpSolutionTelegram.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace AbpSolutionTelegram.Permissions;

public class AbpSolutionTelegramPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AbpSolutionTelegramPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(AbpSolutionTelegramPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(AbpSolutionTelegramPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(AbpSolutionTelegramPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(AbpSolutionTelegramPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(AbpSolutionTelegramPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpSolutionTelegramResource>(name);
    }
}
