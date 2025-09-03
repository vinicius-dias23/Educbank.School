using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Educbank.School.Disciplinas
{
    public interface IDisciplinaFileAppService
    {
        Task UploadAsync(IFormFile file);
    }
}