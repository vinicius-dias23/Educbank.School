using AutoMapper;
using Educbank.School.Colaboradores;
using Educbank.School.Disciplinas;
using Educbank.School.Turmas;

namespace Educbank.School
{
    public class SchoolApplicationAutoMapperProfile : Profile
    {
        public SchoolApplicationAutoMapperProfile()
        {
            CreateMap<Colaborador, ColaboradorDto>();
            CreateMap<CreateUpdateColaboradorDto, Colaborador>();
            CreateMap<Disciplina, DisciplinaDto>();
            CreateMap<CreateUpdateDisciplinaDto, Disciplina>();
            CreateMap<Turma, TurmaDto>();
            CreateMap<CreateUpdateTurmaDto, Turma>();
        }
    }
}