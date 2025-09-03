using Volo.Abp.Data;
using Volo.Abp.MongoDB;
using MongoDB.Driver;
using Volo.Abp.MongoDB;
using Educbank.School.Colaboradores;
using Educbank.School.Disciplinas;
using Educbank.School.Turmas;

namespace Educbank.School.MongoDB
{
    [ConnectionStringName("Default")]
    public class SchoolMongoDbContext : AbpMongoDbContext
    {
        public IMongoCollection<Colaborador> Colaboradores => Collection<Colaborador>();
        public IMongoCollection<Disciplina> Disciplinas => Collection<Disciplina>();
        public IMongoCollection<Turma> Turmas => Collection<Turma>();

        protected override void CreateModel(IMongoModelBuilder modelBuilder)
        {
            base.CreateModel(modelBuilder);
            modelBuilder.Entity<Colaborador>();
            modelBuilder.Entity<Disciplina>();
            modelBuilder.Entity<Turma>();
        }
    }
}