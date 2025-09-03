using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Educbank.School.Provas
{
    public interface IProvaFileAppService
    {
        Task UploadAsync(IFormFile file);
        Task<ProvaFileDto> GetAsync(string fileName);
    }
}