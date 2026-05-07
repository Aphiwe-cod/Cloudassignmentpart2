using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EventEaseApp.Services
{
    public class BlobService : IBlobService
    {
        private readonly BlobServiceClient _blobServiceClient;

        public BlobService(string connectionString)
        {
            // Initialize BlobServiceClient with the connection string from appsettings.json
            // This client will connect to Azurite because of the "UseDevelopmentStorage=true" setting.
            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        public async Task<string> UploadImageAsync(IFormFile file, string containerName)
        {
            if (file == null || file.Length == 0)
            {
                return null; // No file provided or file is empty, so nothing to upload.
            }

            // Get a client for the specified container (e.g., "venue-images")
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            
            // IMPORTANT: Create the container if it doesn't already exist in Azurite.
            // Azurite does not automatically create containers upon first use.
            await containerClient.CreateIfNotExistsAsync();
            
            // Set public access policy for the container.
            // This allows images to be accessed directly via their URL in your web application.
            // Without this, you would need Shared Access Signatures (SAS) for public access.
            await containerClient.SetAccessPolicyAsync(Azure.Storage.Blobs.Models.PublicAccessType.BlobContainer);

            // Generate a unique filename to prevent overwriting existing blobs.
            // Using a GUID ensures uniqueness, and combining it with the original extension preserves file type.
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            
            // Get a client for the specific blob (the image file).
            var blobClient = containerClient.GetBlobClient(fileName);

            // Upload the file stream to Azure Blob Storage.
            // Using using statement ensures the stream is properly disposed after upload.
            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, true); // The 'true' overwrites if a blob with the same name exists.
            }

            // Return the URI of the uploaded blob. This URI can be stored in your database.
            return blobClient.Uri.ToString();
        }
    }
}
