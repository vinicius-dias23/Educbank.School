using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Educbank.School.Colaboradores
{
    public class Colaborador : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public string NomeCompleto { get; set; }
        public string Cpf { get; set; }
        public DateTime DataNascimento { get; set; }
        public DateTime DataInicio { get; set; }
        public string Cargo { get; set; }

        protected Colaborador() { }

        public Colaborador(Guid id, string nomeCompleto, string cpf, DateTime dataNascimento, DateTime dataInicio, string cargo)
            : base(id)
        {
            NomeCompleto = nomeCompleto;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            DataInicio = dataInicio;
            Cargo = cargo;
        }
    }
}