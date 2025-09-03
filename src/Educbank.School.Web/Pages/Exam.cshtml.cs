using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;
using System.Threading.Tasks;
using Educbank.School.Web.Pages.Employee;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Educbank.School.Web.Pages;

public class ExamModel : SchoolPageModel
{

    public void OnGetAsync()
    {
        if (!ModelState.IsValid)
        {
            throw new UserFriendlyException("Dados inválidos enviados.");
        }
    }
    
    public async Task OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            throw new UserFriendlyException("Dados inválidos enviados.");
        }
    }
}