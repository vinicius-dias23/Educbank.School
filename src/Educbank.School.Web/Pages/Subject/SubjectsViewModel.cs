using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;

namespace Educbank.School.Web.Pages.Subject
{
    public class SubjectViewModel
    {
        [Required]
        [StringLength(256)]
        public string Nome { get; set; }
        
        [Required]
        [TextArea]
        [StringLength(400)]
        public string Descricao { get; set; }
    }
}