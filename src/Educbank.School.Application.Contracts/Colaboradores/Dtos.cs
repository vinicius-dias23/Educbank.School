using System;
using System.ComponentModel.DataAnnotations;

namespace Educbank.School.Colaboradores;

public class CreateUpdateColaboradorDto
{
    [Required(ErrorMessage = "Nome completo é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string NomeCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "CPF é obrigatório")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "CPF deve ter 11 caracteres")]
    public string Cpf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de nascimento é obrigatória")]
    [DataType(DataType.Date)]
    public DateTime DataNascimento { get; set; }

    [Required(ErrorMessage = "Data de início é obrigatória")]
    [DataType(DataType.Date)]
    public DateTime DataInicio { get; set; }

    [Required(ErrorMessage = "Cargo é obrigatório")]
    public string Cargo { get; set; } = string.Empty;
}

public class ColaboradorDto : CreateUpdateColaboradorDto
{
    public Guid Id { get; set; }
}
