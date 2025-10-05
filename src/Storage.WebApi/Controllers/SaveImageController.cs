using Microsoft.AspNetCore.Mvc;
using Storage.WebApi.Services;

[ApiController]
[Route("api/[controller]")]
public class UploadController(IWebHostEnvironment env, SavingImageService service) : ControllerBase
{
    private readonly IWebHostEnvironment _env = env;
    private readonly SavingImageService _service = service;

    // DTO for Swagger-friendly file upload
    public sealed record UploadImageRequest(IFormFile File);

    [HttpGet("get-url")]
    public IActionResult GetUrl()
    {
        // Build the absolute URL using routing (avoids hard-coding paths)
        var absolute = Url.Action(
            action: nameof(UploadImage),
            controller: "Upload",
            values: null,
            protocol: Request.Scheme,
            host: Request.Host.Value
        );

        return Ok(new { url = absolute });
    }

    [HttpPost("upload-image")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage([FromForm] UploadImageRequest form)
    {
        var imageUrl = await _service.SaveImageAsync(form.File, _env, Request);
        return Ok(new { url = imageUrl });
    }

    [HttpDelete("delete-image/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var msg = await _service.DeleteImageAsync(id, _env);
        return Ok(new { message = msg });
    }
}
