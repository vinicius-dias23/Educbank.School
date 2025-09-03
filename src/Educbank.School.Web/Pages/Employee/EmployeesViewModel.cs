using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;

namespace Educbank.School.Web.Pages.Employee
{
    public class EmployeeViewModel
    {
        [Required]
        [StringLength(256)]
        public string Nome { get; set; }
        
        [Required]
        public BigInteger Cpf { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; }

        [Required]
        [StringLength(256)]
        public string Cargo { get; set; }
    }
}