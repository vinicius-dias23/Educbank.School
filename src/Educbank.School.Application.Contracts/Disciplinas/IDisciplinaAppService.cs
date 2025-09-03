using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Educbank.School.Disciplinas
{
    public interface IDisciplinaAppService : 
        ICrudAppService<
            DisciplinaDto,             
            Guid,                       
            PagedAndSortedResultRequestDto, 
            CreateUpdateDisciplinaDto>     
    {
    }
}