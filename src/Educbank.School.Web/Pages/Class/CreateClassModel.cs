using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Educbank.School.Colaboradores;
using Educbank.School.Disciplinas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;

namespace Educbank.School.Web.Pages.Class
{
    public class CreateClassModel : PageModel
    {
        private readonly IColaboradorAppService _colaboradorAppService;
        private readonly IDisciplinaAppService _disciplinaAppService;
        
        public CreateClassModel(
            IColaboradorAppService colaboradorAppService,
            IDisciplinaAppService disciplinaAppService)
        {
            _colaboradorAppService = colaboradorAppService;
            _disciplinaAppService = disciplinaAppService;
        }
        
        [BindProperty]
        public ClassViewModel Class { get; set; }
        public List<SelectListItem> Colaboradores { get; set; }
        public List<SelectListItem> Disciplinas { get; set; }
        
        public async Task OnGetAsync()
        {
            Class = new ClassViewModel();

            var colaboradores = await _colaboradorAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            Colaboradores = colaboradores.Items
                .Select(x => new SelectListItem(x.NomeCompleto, x.Id.ToString()))
                .ToList();

            var disciplinas = await _disciplinaAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            Disciplinas = disciplinas.Items
                .Select(x => new SelectListItem(x.Nome, x.Id.ToString()))
                .ToList();
        }

        public async Task OnPostAsync()
        {
            if (ModelState.IsValid)
            {

            }
        }
    }
}