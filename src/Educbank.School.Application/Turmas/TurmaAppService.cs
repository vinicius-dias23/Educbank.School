using Volo.Abp.Application.Services;
using Educbank.School.Turmas;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq.Expressions;
using Educbank.School;
using Educbank.School.Localization;
using Educbank.School.Turmas.Events;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus.Local;
using Volo.Abp.Uow;

public class TurmaAppService : CrudAppService<
        Turma,
        TurmaDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateTurmaDto>,
        ITurmaAppService
{
    private readonly IRepository<Turma, Guid> _turmaRepository;
    private readonly IStringLocalizer<SchoolResource> _localizer;
    private readonly ILocalEventBus _localEventBus;
    public TurmaAppService(IRepository<Turma, Guid> repository, ILocalEventBus localEventBus) : base(repository)
    {
        _turmaRepository = repository;
        _localEventBus = localEventBus;
    }
    
    public override async Task<TurmaDto> CreateAsync(CreateUpdateTurmaDto input)
    {
            var turma = ObjectMapper.Map<CreateUpdateTurmaDto, Turma>(input);

            var existingTurma = await _turmaRepository.FindAsync(turma.Id);
            _turmaRepository.FindAsync(new InvoiceIsPendingSpecification(turma.Nome));
            if (existingTurma != null)
            {
                throw new BusinessException(SchoolDomainErrorCodes.ClassAlreadyExistsCode, SchoolDomainErrorCodes.ClassAlreadyExists);
            }
            
            await _turmaRepository.InsertAsync(turma, autoSave: true);
            await _localEventBus.PublishAsync(new TurmaCriadaEvent(turma.Id, turma.Nome));
            return ObjectMapper.Map<Turma, TurmaDto>(turma);
    }
}


public class InvoiceIsPendingSpecification : Volo.Abp.Specifications.Specification<Turma>
   {
       public string Name = "Pending";

       public InvoiceIsPendingSpecification(string nome)
       {
           Name = nome;
       }

       public override Expression<Func<Turma, bool>> ToExpression()
       {
           return c => c.Nome == Name;
       }
   }