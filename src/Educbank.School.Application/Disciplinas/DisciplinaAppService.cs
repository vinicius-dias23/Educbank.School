using Volo.Abp.Application.Services;
using Educbank.School.Disciplinas;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using Volo.Abp.Application.Dtos;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;

public class DisciplinaAppService : CrudAppService<
        Disciplina,
        DisciplinaDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDisciplinaDto>,
        IDisciplinaAppService
{

    

    public DisciplinaAppService(IRepository<Disciplina, Guid> repository) : base(repository)
    {
    }
    
}