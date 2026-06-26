using FinanceFlow.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FinanceFlow.API.Controllers;

[Route("api/uploads")]
public class UploadsController : BaseController
{
    private static readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".pdf"];
    private const long _maxBytes = 5 * 1024 * 1024;

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("Arquivo inválido."));

        if (file.Length > _maxBytes)
            return BadRequest(ApiResponse<object>.Fail("Arquivo muito grande (máx 5MB)."));

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(ext))
            return BadRequest(ApiResponse<object>.Fail("Tipo não permitido. Use jpg, jpeg, png, webp ou pdf."));

        var dir = Path.Combine("/app/uploads", UsuarioId.ToString());
        Directory.CreateDirectory(dir);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(dir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var url = $"/api/uploads/{UsuarioId}/{fileName}";
        return Ok(ApiResponse<object>.Ok(new { url }, "Upload realizado."));
    }

    [HttpGet("{userId:int}/{fileName}")]
    public IActionResult Download(int userId, string fileName)
    {
        if (userId != UsuarioId)
            return Forbid();

        if (fileName.Contains('/') || fileName.Contains('\\') || fileName.Contains(".."))
            return BadRequest(ApiResponse<object>.Fail("Nome inválido."));

        var filePath = Path.Combine("/app/uploads", userId.ToString(), fileName);
        if (!System.IO.File.Exists(filePath))
            return NotFound(ApiResponse<object>.Fail("Arquivo não encontrado."));

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var contentType = ext switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        return PhysicalFile(filePath, contentType);
    }
}
