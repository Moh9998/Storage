
using Storage.WebApi.Model;

namespace Storage.WebApi.DataAcess.Repository
{
    public class ImageRepo : IImageRepo
    {
        private readonly ApplicationContext.ApplicationDbContext _context;

        public ImageRepo(ApplicationContext.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Image> AddImageAsync(Image image, CancellationToken ct = default)
        {
            await _context.Images.AddAsync(image, ct);
            await _context.SaveChangesAsync(ct);
            return image;
        }

        public async Task<Image?> GetImageByIdAsync(string id, CancellationToken ct = default)
        {
            return await _context.Images.FindAsync([id], ct);
        }

        public async Task<bool> DeleteImageAsync(string id, CancellationToken ct = default)
        {
            var image = await _context.Images.FindAsync([id], ct);
            if (image is null) return false;

            _context.Images.Remove(image);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }

}
