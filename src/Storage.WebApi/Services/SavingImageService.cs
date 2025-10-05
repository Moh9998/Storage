namespace Storage.WebApi.Services;
public class SavingImageService(IImageRepo repo)
{
        private readonly IImageRepo _repo = repo;

        public async Task<string> SaveImageAsync(IFormFile file, IWebHostEnvironment env, HttpRequest request)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.");

            // Ensure wwwroot exists
            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            string uploadsFolder = Path.Combine(webRoot, "Images");
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid( ) + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            string baseUrl = $"{request.Scheme}://{request.Host}";
            string imageUrl = $"{baseUrl}/Images/{uniqueFileName}";

            var image = new Model.Image {
                Id = uniqueFileName,
                FileName = Guid.NewGuid().ToString(),
                ContentType = file.ContentType,
                Size = file.Length,
                Url = imageUrl,
                UploadedAt = DateTime.UtcNow
            };

            await _repo.AddImageAsync(image);
            return imageUrl;
        }
        
        

        //  Delete an image from both disk and database
        public async Task<string> DeleteImageAsync(string id, IWebHostEnvironment env)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Image ID cannot be null or empty.", nameof(id));

            // Retrieve the image record
            var image = await _repo.GetImageByIdAsync(id);
            if (image == null)
                return "Image not found.";

            // Build file path to delete
            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            string uploadsFolder = Path.Combine(webRoot, "Images");
            string filePath = Path.Combine(uploadsFolder, image.FileName);

            // Try to delete the file from disk
            try
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch (Exception ex)
            {
                // Log the failure but continue deleting DB record
                Console.WriteLine($"Failed to delete file: {ex.Message}");
            }

            // Remove DB record
            await _repo.DeleteImageAsync(id);

            return "Image successfully deleted.";
        }
}

