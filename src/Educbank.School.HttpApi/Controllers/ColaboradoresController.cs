using System;
using System.Linq;
using System.Threading.Tasks;
using Educbank.School.Colaboradores;
using Educbank.School.Localization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Validation;

namespace Educbank.School.Controllers;

[Route("api/colaboradores")]
public class ColaboradoresController : AbpController
{
    private readonly IColaboradorAppService _service;

    public ColaboradoresController(IColaboradorAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<PagedResultDto<ColaboradorDto>> GetListAsync(PagedAndSortedResultRequestDto input) => _service.GetListAsync(input);

    [HttpGet("{id}")]
    public Task<ColaboradorDto> GetAsync(Guid id) => _service.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<ColaboradorDto>> CreateAsync([FromBody] CreateUpdateColaboradorDto input)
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
    public Task<ColaboradorDto> UpdateAsync(Guid id, [FromBody] CreateUpdateColaboradorDto input) => _service.UpdateAsync(id, input);

    [HttpDelete("{id}")]
    public Task DeleteAsync(Guid id) => _service.DeleteAsync(id);
}
