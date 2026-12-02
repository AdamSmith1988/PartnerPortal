using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PartnerPortal.Data;
using PartnerPortal.Models;
using System.Text;

namespace PartnerPortal.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Dashboard
        public IActionResult Index()
        {
            int partnerId = GetCurrentPartnerId();

            var model = new DashboardViewModel
            {
                Learners = _db.Learners
                    .Where(l => l.PartnerId == partnerId)
                    .OrderByDescending(l => l.CreatedAt)
                    .ToList(),

                Documents = _db.Documents
                    .Where(d => d.PartnerId == partnerId)
                    .OrderByDescending(d => d.UploadedAt)
                    .ToList()
            };

            ViewBag.TotalLearners = model.Learners.Count;
            ViewBag.TotalDocuments = model.Documents.Count;

            return View(model);
        }

        // Add Learner
        [HttpPost]
        public IActionResult AddLearner(Learner learner)
        {
            learner.PartnerId = GetCurrentPartnerId();
            learner.CreatedAt = DateTime.UtcNow;

            _db.Learners.Add(learner);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Upload Document
        [HttpPost]
        public IActionResult UploadDocument(string title, IFormFile file)
        {
            int partnerId = GetCurrentPartnerId();

            if (file != null && file.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(stream);

                var doc = new Document
                {
                    PartnerId = partnerId,
                    Title = title,
                    FilePath = "/uploads/" + fileName,
                    UploadedAt = DateTime.UtcNow
                };

                _db.Documents.Add(doc);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Delete Document
        [HttpPost]
        public IActionResult DeleteDocument(int id)
        {
            int partnerId = GetCurrentPartnerId();

            var doc = _db.Documents.FirstOrDefault(d => d.Id == id && d.PartnerId == partnerId);
            if (doc != null)
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", doc.FilePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);

                _db.Documents.Remove(doc);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Download CSV
        public IActionResult DownloadLearnersCsv()
        {
            int partnerId = GetCurrentPartnerId();
            var learners = _db.Learners.Where(l => l.PartnerId == partnerId).ToList();

            var csv = new StringBuilder();
            csv.AppendLine("FirstName,LastName,Email,Dob,Course");

            foreach (var l in learners)
                csv.AppendLine($"{l.FirstName},{l.LastName},{l.Email},{l.Dob?.ToString("yyyy-MM-dd")},{l.Course}");

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "learners.csv");
        }

        // Helper: get logged-in partner
        private int GetCurrentPartnerId()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var partner = _db.Partners.FirstOrDefault(p => p.UserId == userId);

            if (partner == null)
                throw new Exception("Partner not found");

            return partner.Id;
        }
    }
}