namespace phierma_homes.Helper
{
    using Azure.Storage.Blobs;
    using Azure.Storage.Blobs.Models;

    public class AzureBlobService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureBlobService(string connectionString, string containerName)
        {
            _containerClient = new BlobContainerClient(connectionString, containerName);
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var blobName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var blobClient = _containerClient.GetBlobClient(blobName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = file.ContentType });
            }

            return blobClient.Uri.ToString(); // Return the public URL
        }
    }

}
