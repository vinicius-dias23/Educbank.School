using System.IO;
using Educbank.School.Disciplinas;
using Educbank.School.MongoDB;
using Educbank.School.Provas;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.Account;
using Volo.Abp.Identity;
using Volo.Abp.AutoMapper;
using Volo.Abp.BlobStoring;
using Volo.Abp.BlobStoring.FileSystem;
using Volo.Abp.BlobStoring.Minio;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Modularity;
using Volo.Abp.TenantManagement;

namespace Educbank.School;

[DependsOn(
    typeof(SchoolMongoDbModule),
    typeof(SchoolDomainModule),
    typeof(SchoolApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpAccountApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(AbpBlobStoringMinioModule),
    typeof(AbpBlobStoringModule)
    )]
    public class SchoolApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<SchoolApplicationModule>();
        });
        
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container =>
            {
                container.UseMinio(minio =>
                {
                    minio.EndPoint = "localhost:9000";
                    minio.AccessKey = "minioadmin";
                    minio.SecretKey = "minioadmin";
                    minio.BucketName = "provas";
                });
            });
        });
        
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.Configure<ProvaFileContainer>(container =>
            {
                container.ProviderType = typeof(MinioBlobProvider);
                container.IsMultiTenant = true;
            });
        });
        
        
    }
}
