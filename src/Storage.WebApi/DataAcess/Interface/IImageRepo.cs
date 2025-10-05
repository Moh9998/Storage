using Storage.WebApi.Model;

public interface IImageRepo
{
    Task<Image> AddImageAsync(Image image, CancellationToken ct = default);
    Task<Image?> GetImageByIdAsync(string id, CancellationToken ct = default);
    Task<bool> DeleteImageAsync(string id, CancellationToken ct = default);


}
