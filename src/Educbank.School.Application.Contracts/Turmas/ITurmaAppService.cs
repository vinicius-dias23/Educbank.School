using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Educbank.School.Turmas
{
    public interface ITurmaAppService : 
        ICrudAppService<
            TurmaDto,             
            Guid,                       
            PagedAndSortedResultRequestDto, 
            CreateUpdateTurmaDto>     
    {
    }
}