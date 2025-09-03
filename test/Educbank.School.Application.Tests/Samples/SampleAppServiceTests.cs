using System;
using System.Collections.Generic;
using Shouldly;
using System.Threading.Tasks;
using Educbank.School.Colaboradores;
using Educbank.School.Turmas;
using Volo.Abp;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Validation;
using Xunit;

namespace Educbank.School.Samples;

/* This is just an example test class.
 * Normally, you don't test code of the modules you are using
 * (like IIdentityUserAppService here).
 * Only test your own application services.
 */
public abstract class SampleAppServiceTests<TStartupModule> : SchoolApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IIdentityUserAppService _userAppService;
    private readonly ITurmaAppService _turmaAppService;

    protected SampleAppServiceTests()
    {
        _userAppService = GetRequiredService<IIdentityUserAppService>();
        _turmaAppService = GetRequiredService<ITurmaAppService>();
    }

    [Fact]
    public async Task Initial_Data_Should_Contain_Admin_User()
    {
        //Act
        var result = await _userAppService.GetListAsync(new GetIdentityUsersInput());

        //Assert
        result.TotalCount.ShouldBeGreaterThan(0);
        result.Items.ShouldContain(u => u.UserName == "admin");
    }
    
    [Fact(DisplayName = "Deve criar uma turma válida")]
    public async Task Should_Create_Turma()
    {
        // Arrange
        var input = new CreateUpdateTurmaDto
        {
            Nome = "1º Ano A"
        };

        // Act
        var turma = await _turmaAppService.CreateAsync(input);
        var loaded = await _turmaAppService.GetAsync(turma.Id);

        // Assert
        loaded.Id.ShouldBe(turma.Id);
        loaded.Nome.ShouldBe("1º Ano A");
    }

    [Fact(DisplayName = "Não deve permitir nomes duplicados dentro do mesmo tenant")]
    public async Task Should_Not_Create_Duplicate_Turma()
    {
        // Arrange
        var dto = new CreateUpdateTurmaDto { Nome = "Duplicada" };
        await _turmaAppService.CreateAsync(dto);

        // Act & Assert
        await Should.ThrowAsync<BusinessException>(async () =>
        {
            await _turmaAppService.CreateAsync(dto);
        });
    }

    [Fact(DisplayName = "Validação: nome é obrigatório")]
    public async Task Should_Throw_Validation_If_Name_Is_Empty()
    {
        // Arrange
        var dto = new CreateUpdateTurmaDto { Nome = string.Empty };

        // Act & Assert
        await Should.ThrowAsync<AbpValidationException>(async () =>
        {
            await _turmaAppService.CreateAsync(dto);
        });
    }
}
