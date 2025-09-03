using System;
using System.Linq;
using System.Threading.Tasks;
using Educbank.School.Turmas;
using Educbank.School.Localization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Validation;

namespace Educbank.School.Controllers;

[Route("api/turmas")]
public class TurmasController : AbpController
{
    private readonly ITurmaAppService _service;

    public TurmasController(ITurmaAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<PagedResultDto<TurmaDto>> GetListAsync(PagedAndSortedResultRequestDto input) => _service.GetListAsync(input);

    [HttpGet("{id}")]
    public Task<TurmaDto> GetAsync(Guid id) => _service.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<TurmaDto>> CreateAsync([FromBody] CreateUpdateTurmaDto input)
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
    public Task<TurmaDto> UpdateAsync(Guid id, [FromBody] CreateUpdateTurmaDto input) => _service.UpdateAsync(id, input);

    [HttpDelete("{id}")]
    public Task DeleteAsync(Guid id) => _service.DeleteAsync(id);
}
