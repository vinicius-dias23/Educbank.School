using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Educbank.School.Web.Pages.Subject
{
    public class SubjectModal : PageModel
    {
        [BindProperty]
        public SubjectViewModel Subject { get; set; }

        public void OnGet()
        {
            Subject = new SubjectViewModel();
        }

        public async Task OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                
            }
        }
    }
}