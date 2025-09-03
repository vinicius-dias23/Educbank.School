using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Educbank.School.Provas;
using Volo.Abp.AspNetCore.Mvc;

namespace Educbank.School.Controllers.Provas
{
    [Route("api/provas/files")]
    public class ProvaFileController : AbpController
    {
        private readonly IProvaFileAppService _appService;

        public ProvaFileController(IProvaFileAppService appService)
        {
            _appService = appService;
        }

        [HttpPost]
        public async Task<IActionResult> UploadAsync(IFormFile file)
        {
            await _appService.UploadAsync(file);
            return NoContent();
        }

        [HttpGet("{fileName}")]
        public async Task<ProvaFileDto> GetAsync(string fileName)
        {
            return await _appService.GetAsync(fileName);
        }
        
        /* [HttpGet]
        [Route("api/app/prova-file")]
        public async Task<List<ProvaFileDto>> GetListAsync()
        {
            return await _provaFileAppService.GetListAsync();
        } */
    }
}