using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Educbank.School.Turmas;

public class CreateUpdateTurmaDto
{
    [Required(ErrorMessage = "Nome da turma é obrigatório")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;
    
    public List<Guid> ColaboradorIds { get; set; } = new();

    public List<Guid> DisciplinaIds { get; set; } = new();
}

public class TurmaDto : CreateUpdateTurmaDto
{
    public Guid Id { get; set; }
}
