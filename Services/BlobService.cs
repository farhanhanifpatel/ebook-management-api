using Azure.Storage.Blobs;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Book_System.Services {
    public class BlobService : IBlobService
    {
        private readonly IConfiguration _config;

        public BlobService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            var connectionString = _config["AzureBlob:ConnectionString"];
            var containerName = _config["AzureBlob:ContainerName"];

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            await containerClient.CreateIfNotExistsAsync();

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            var blobClient = containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, true);

            return blobClient.Uri.ToString();
        }
    }
}
