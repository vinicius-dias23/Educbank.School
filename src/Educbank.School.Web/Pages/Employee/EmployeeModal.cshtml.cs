using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Educbank.School.Web.Pages.Employee
{
    public class EmployeeModal : PageModel
    {
        [BindProperty]
        public EmployeeViewModel Employee { get; set; }

        public void OnGet()
        {
            Employee = new EmployeeViewModel();
        }

        public async Task OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                
            }
        }
    }
}