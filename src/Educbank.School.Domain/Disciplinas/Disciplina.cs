using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Educbank.School.Disciplinas
{
    public class Disciplina : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }

        protected Disciplina() { }

        public Disciplina(Guid id, string nome, string descricao)
            : base(id)
        {
            Nome = nome;
            Descricao = descricao;
        }
    }
}