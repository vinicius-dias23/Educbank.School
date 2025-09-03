using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Educbank.School.Colaboradores
{
    public interface IColaboradorAppService : 
        ICrudAppService<
            ColaboradorDto,             // DTO de retorno
            Guid,                       // Tipo da chave
            PagedAndSortedResultRequestDto, // Filtro padrão
            CreateUpdateColaboradorDto>     // DTO de criação/atualização
    {
    }
}