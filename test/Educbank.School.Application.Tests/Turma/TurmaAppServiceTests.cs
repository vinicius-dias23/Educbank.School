// =============================================
// TurmaAppServiceTests.cs
// Testes de inserção de Turmas
// =============================================
using System;
using System.Threading.Tasks;
using Educbank.School.Turmas;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Modularity;
using Volo.Abp.Validation;
using Xunit;

namespace Educbank.School.Turma
{
    public abstract class TurmaAppServiceTests<TStartupModule> : SchoolApplicationTestBase<TStartupModule>
        where TStartupModule : IAbpModule
    {
        private readonly ITurmaAppService _turmaAppService;

        protected TurmaAppServiceTests()
        {
            _turmaAppService = GetRequiredService<ITurmaAppService>();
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
}
