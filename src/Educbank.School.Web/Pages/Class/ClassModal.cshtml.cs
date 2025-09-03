using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Educbank.School.Colaboradores;
using Educbank.School.Disciplinas;
using Educbank.School.Turmas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.Application.Dtos;

namespace Educbank.School.Web.Pages.Class
{
    public class ClassModal : PageModel
    {
        [BindProperty]
        public ClassViewModel Class { get; set; }
        public List<SelectListItem> Colaboradores { get; set; }
        public List<SelectListItem> Disciplinas { get; set; }
        
        private readonly IColaboradorAppService _colaboradorAppService;
        private readonly IDisciplinaAppService _disciplinaAppService;
        private readonly ITurmaAppService _turmaAppService;
        
        public async Task OnGetAsync(Guid? id)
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
            
            if (id.HasValue) // Modo edição
            {
                var turma = await _turmaAppService.GetAsync(id.Value);
                Class.Nome = turma.Nome;
                Class.Colaboradores = turma.ColaboradorIds.Select(id => id.ToString()).ToList();
                Class.Disciplinas = turma.DisciplinaIds.Select(id => id.ToString()).ToList();   // Idem
            }
        }
        
        /* public void OnGet()
        {
            Class = new ClassViewModel();
        } */

        public async Task OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                
            }
        }
    }
}