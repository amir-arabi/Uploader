using Microsoft.AspNetCore.Mvc;

namespace Uploader.Controllers;

public class HomeController(IWebHostEnvironment env) : Controller
{
    public IActionResult Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
        {
            return RedirectToAction("Login", "Account");
        }

        ViewBag.Username = HttpContext.Session.GetString("Username");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file, string description)
    {
        if (file == null || file.Length == 0)
        {
            ViewBag.Message = "Please select a file.";
            return View("Index");
        }

        if (file.Length > 104857600)
        {
            ViewBag.Message = "The file size should not exceed 100 MB.";
            return View("Index");
        }

        var allowedExtensions = new[] { ".rar", ".zip" };
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(extension))
        {
            ViewBag.Message = "File type is not allowed.";
            return View("Index");
        }

        var uploadsFolder = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        ViewBag.Message = $"File {file.FileName} uploaded successfully";
        ViewBag.FileName = uniqueFileName;
        return View("Index");
    }
}
