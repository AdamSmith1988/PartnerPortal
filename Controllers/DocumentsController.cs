using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PartnerPortal.Data;
using PartnerPortal.Models;
using System.IO;
using System.Linq;

namespace PartnerPortal.Controllers
{
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly AppDbContext _db;

        public DocumentsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Documents
        public IActionResult Index()
        {
            int partnerId = GetCurrentPartnerId();

            var documents = _db.Documents
                .Where(d => d.PartnerId == partnerId)
                .OrderByDescending(d => d.UploadedAt)
                .ToList();

            return View(documents);
        }

        // POST: /Documents/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upload(IFormFile file, string title)
        {
            if (file == null || string.IsNullOrEmpty(title))
            {
                TempData["Error"] = "File and title are required.";
                return RedirectToAction("Index");
            }

            int partnerId = GetCurrentPartnerId();

            // Ensure the uploads folder exists
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            Directory.CreateDirectory(uploadsFolder);

            // Save the file
            var fileName = Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Save record to database
            var document = new Document
            {
                PartnerId = partnerId,
                Title = title,
                FilePath = "/uploads/" + fileName,
                UploadedAt = DateTime.UtcNow
            };

            _db.Documents.Add(document);
            _db.SaveChanges();

            TempData["Message"] = "Document uploaded successfully.";
            return RedirectToAction("Index");
        }

        // POST: /Documents/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            int partnerId = GetCurrentPartnerId();

            var document = _db.Documents.FirstOrDefault(d => d.Id == id && d.PartnerId == partnerId);
            if (document == null)
            {
                TempData["Error"] = "Document not found.";
                return RedirectToAction("Index");
            }

            // Delete the physical file
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", document.FilePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            // Remove from database
            _db.Documents.Remove(document);
            _db.SaveChanges();

            TempData["Message"] = "Document deleted successfully.";
            return RedirectToAction("Index");
        }

        // Helper method to get current partner
        private int GetCurrentPartnerId()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "PartnerId");
            if (claim != null && int.TryParse(claim.Value, out int partnerId))
                return partnerId;

            throw new Exception("Partner not logged in.");
        }
    }
}