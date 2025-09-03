using System;
using System.ComponentModel.DataAnnotations;

namespace Educbank.School.Disciplinas;

public class CreateUpdateDisciplinaDto
{
    [Required(ErrorMessage = "Nome da disciplina é obrigatório")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrição é obrigatória")]
    public string Descricao { get; set; } = string.Empty;
}

public class DisciplinaDto : CreateUpdateDisciplinaDto
{
    public Guid Id { get; set; }
}
