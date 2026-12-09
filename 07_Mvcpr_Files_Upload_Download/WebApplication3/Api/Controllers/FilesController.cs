using Microsoft.AspNetCore.Mvc;
namespace WebApplication3.Controllers;
public class FilesController : Controller {
    private readonly string _p;
    public FilesController(IWebHostEnvironment env) {
        _p = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads");
        if (!Directory.Exists(_p)) Directory.CreateDirectory(_p);
    }
    public IActionResult Index() => View(Directory.GetFiles(_p).Select(Path.GetFileName).ToList());
    [HttpPost] public async Task<IActionResult> Upload(IFormFile? file) {
        if (file != null && file.Length > 0) {
            var name = Path.GetFileName(file.FileName);
            using var s = new FileStream(Path.Combine(_p, name), FileMode.Create);
            await file.CopyToAsync(s);
        }
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Download(string fileName) {
        var path = Path.Combine(_p, Path.GetFileName(fileName));
        return System.IO.File.Exists(path) ? PhysicalFile(path, "application/octet-stream", fileName) : NotFound();
    }
}
