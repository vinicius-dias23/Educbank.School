using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Volo.Abp.BlobStoring;

namespace Educbank.School.Disciplinas
{
    public class DisciplinaFileAppService : SchoolAppService, IDisciplinaFileAppService
    {
        private readonly IBlobContainer<DisciplinaFileContainer> _blobContainer;

        public DisciplinaFileAppService(IBlobContainer<DisciplinaFileContainer> blobContainer)
        {
            _blobContainer = blobContainer;
        }

        public async Task UploadAsync(IFormFile file)
        {
            await _blobContainer.SaveAsync(
                file.FileName,
                file.OpenReadStream(),
                overrideExisting: true
            );
        }
    }
}