using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace EventEaseApp.Services
{
    public interface IBlobService
    {
        /// <summary>
        /// Uploads an image file to a specified blob container.
        /// </summary>
        /// <param name="file">The IFormFile representing the image to upload.</param>
        /// <param name="containerName">The name of the container to upload the image to (e.g., "venue-images").</param>
        /// <returns>The URI of the uploaded blob, or null if the file is empty.</returns>
        Task<string> UploadImageAsync(IFormFile file, string containerName);
    }
}
