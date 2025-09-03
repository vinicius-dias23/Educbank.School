using Volo.Abp.Application.Services;
using Educbank.School.Colaboradores;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

public class ColaboradorAppService : CrudAppService<
        Colaborador,
        ColaboradorDto, // DTO para listagem
        Guid, // Tipo do Id
        PagedAndSortedResultRequestDto, // Filtro padrão
        CreateUpdateColaboradorDto>, // DTO de criação/atualização
        IColaboradorAppService // Interface opcional
{
    public ColaboradorAppService(IRepository<Colaborador, Guid> repository) : base(repository)
    {
    }
}