using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;

namespace Educbank.School.Web.Pages.Class
{
    public class ClassViewModel
    {
        [Required]
        [StringLength(256)]
        public string Nome { get; set; }
        
        public List<string> Colaboradores { get; set; }
        
        public List<string> Disciplinas { get; set; }
    }
}