using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Volo.Abp.Application.Services;
using Volo.Abp.BlobStoring;

namespace Educbank.School.Provas
{
    public class ProvaFileAppService : ApplicationService, IProvaFileAppService
    {
        private readonly IBlobContainer<ProvaFileContainer> _blobContainer;
        private readonly IConfiguration _configuration;

        public ProvaFileAppService(IBlobContainer<ProvaFileContainer> blobContainer, IConfiguration configuration)
        {
            _blobContainer = blobContainer;
            _configuration = configuration;
        }

        public async Task UploadAsync(IFormFile file)
        {
            await _blobContainer.SaveAsync(file.FileName, file.OpenReadStream(), true);
        }

        public async Task<ProvaFileDto> GetAsync(string fileName)
        {
            var endpoint = _configuration["Minio:Endpoint"];
            var bucket = _configuration["Minio:Bucket"];

            var url = $"https://{endpoint}/{bucket}/{fileName}";

            return new ProvaFileDto
            {
                FileName = fileName,
                Url = url
            };
        }
    }
}