using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Educbank.School.Turmas
{
    public class Turma : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public string Nome { get; set; }
        
        public List<Guid> ColaboradorIds { get; set; } = new();
        
        public List<Guid> DisciplinaIds { get; set; } = new();

        protected Turma() { }

        public Turma(Guid id, string nome)
            : base(id)
        {
            Nome = nome;
        }
    }
}