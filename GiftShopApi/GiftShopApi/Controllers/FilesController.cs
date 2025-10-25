using Microsoft.AspNetCore.Mvc;

namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FilesController> _logger;

        public FilesController(IWebHostEnvironment env, ILogger<FilesController> logger)
        {
            _env = env;
            _logger = logger;
        }

        public record UploadResult(string url, string path, string fileName, long size);

        // POST: api/Files
        // prima multipart/form-data sa poljem "file"
        [HttpPost]
        [RequestSizeLimit(20_000_000)] // 20 MB
        public async Task<ActionResult<UploadResult>> Upload([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Nijedan fajl nije poslat." });

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext))
                return BadRequest(new { message = "Dozvoljene ekstenzije: .jpg, .jpeg, .png, .webp, .gif" });

            // wwwroot/uploads
            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var uploadsRoot = Path.Combine(webRoot, "uploads");
            Directory.CreateDirectory(uploadsRoot);

            var finalName = $"{Guid.NewGuid():N}{ext}";
            var savePath = Path.Combine(uploadsRoot, finalName);

            await using (var stream = System.IO.File.Create(savePath))
            {
                await file.CopyToAsync(stream);
            }

            // javni URL do fajla
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var relativePath = $"/uploads/{finalName}"; // <— ovo čuvaj u bazi
            var absoluteUrl = $"{baseUrl}{relativePath}";

            return Ok(new UploadResult(absoluteUrl, relativePath, finalName, file.Length));
        }
    }
}
