using System;
using System.Linq;
using System.Threading.Tasks;
using Educbank.School.Disciplinas;
using Educbank.School.Localization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Validation;

namespace Educbank.School.Controllers;

[Route("api/disciplinas")]
public class DisciplinasController : AbpController
{
    private readonly IDisciplinaAppService _service;

    public DisciplinasController(IDisciplinaAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<PagedResultDto<DisciplinaDto>> GetListAsync(PagedAndSortedResultRequestDto input) => _service.GetListAsync(input);

    [HttpGet("{id}")]
    public Task<DisciplinaDto> GetAsync(Guid id) => _service.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<DisciplinaDto>> CreateAsync([FromBody] CreateUpdateDisciplinaDto input)
    {
        try
        {
            var result = await _service.CreateAsync(input);
            return Ok(result);
        }
        catch (AbpValidationException ex)
        {
            foreach (var error in ex.ValidationErrors)
            {
                ModelState.AddModelError(error.MemberNames.FirstOrDefault() ?? string.Empty, error.ErrorMessage);
            }
            return BadRequest(ModelState);
        }
    }

    [HttpPut("{id}")]
    public Task<DisciplinaDto> UpdateAsync(Guid id, [FromBody] CreateUpdateDisciplinaDto input) => _service.UpdateAsync(id, input);

    [HttpDelete("{id}")]
    public Task DeleteAsync(Guid id) => _service.DeleteAsync(id);
}
