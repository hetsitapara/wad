using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using UniVolunteer.Web.Data;

namespace UniVolunteer.Web.Controllers
{
    // Generates a simple PDF certificate for a volunteer for a given event
    [Authorize(Roles = "Volunteer,NgoAdmin,SuperAdmin")]
    public class CertificatesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        public CertificatesController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> ForEvent(int eventId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var profile = await _db.VolunteerProfiles.FirstOrDefaultAsync(v => v.UserId == user.Id);
            if (profile == null) return NotFound("Volunteer profile not found.");

            var attendance = await _db.Attendances.Include(a => a.Event)
                .FirstOrDefaultAsync(a => a.EventId == eventId && a.VolunteerProfileId == profile.Id);
            if (attendance == null) return NotFound("No attendance found for this event.");

            var doc = new PdfDocument();
            var page = doc.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            var titleFont = new XFont("Arial", 24, XFontStyle.Bold);
            var textFont = new XFont("Arial", 14, XFontStyle.Regular);

            gfx.DrawString("Certificate of Participation", titleFont, XBrushes.DarkBlue, new XRect(0, 80, page.Width, 40), XStringFormats.TopCenter);
            gfx.DrawString($"This certifies that {profile.FullName ?? user.Email}", textFont, XBrushes.Black, new XRect(0, 150, page.Width, 30), XStringFormats.TopCenter);
            gfx.DrawString($"participated in '{attendance.Event!.Title}'", textFont, XBrushes.Black, new XRect(0, 180, page.Width, 30), XStringFormats.TopCenter);
            gfx.DrawString($"on {attendance.Event.StartDate:MMMM dd, yyyy}", textFont, XBrushes.Black, new XRect(0, 210, page.Width, 30), XStringFormats.TopCenter);
            gfx.DrawString($"Hours: {attendance.HoursAttended:0.##}", textFont, XBrushes.Black, new XRect(0, 240, page.Width, 30), XStringFormats.TopCenter);
            gfx.DrawString($"Issued: {DateTime.UtcNow:MMMM dd, yyyy}", textFont, XBrushes.Gray, new XRect(0, 290, page.Width, 30), XStringFormats.TopCenter);

            using var stream = new MemoryStream();
            doc.Save(stream, false);
            return File(stream.ToArray(), "application/pdf", $"Certificate_Event_{eventId}.pdf");
        }
    }
}


