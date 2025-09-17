using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniVolunteer.Web.Data;
using UniVolunteer.Web.Models;

namespace UniVolunteer.Web.Controllers
{
    // Handles listing events, registration with waitlist, and attendance stubs
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public EventsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var eventsList = await _db.Events.Include(e => e.Ngo).OrderBy(e => e.StartDate).ToListAsync();
            return View(eventsList);
        }

        [Authorize(Roles = "NgoAdmin,SuperAdmin")]
        public async Task<IActionResult> Create()
        {
            // SuperAdmin can see all NGOs; NgoAdmin sees only NGOs they own
            if (User.IsInRole("SuperAdmin"))
            {
                ViewBag.Ngos = await _db.Ngos.Include(n => n.AdminUser).ToListAsync();
            }
            else
            {
                var user = await _userManager.GetUserAsync(User);
                ViewBag.Ngos = await _db.Ngos.Where(n => n.AdminUserId == user!.Id).ToListAsync();
            }
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "NgoAdmin,SuperAdmin")]
        public async Task<IActionResult> Create(Event model)
        {
            if (!ModelState.IsValid) return View(model);
            // Validate that NgoAdmin can only create under their own NGO
            if (User.IsInRole("NgoAdmin"))
            {
                var user = await _userManager.GetUserAsync(User);
                var ownsNgo = await _db.Ngos.AnyAsync(n => n.Id == model.NgoId && n.AdminUserId == user!.Id);
                if (!ownsNgo)
                {
                    ModelState.AddModelError(string.Empty, "You can only create events for your own NGO.");
                    return await Create();
                }
            }
            _db.Events.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "NgoAdmin,SuperAdmin")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            ViewBag.Ngos = await _db.Ngos.ToListAsync();
            return View(ev);
        }

        [HttpPost]
        [Authorize(Roles = "NgoAdmin,SuperAdmin")]
        public async Task<IActionResult> Edit(int id, Event model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.Events.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "NgoAdmin,SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Volunteer,SuperAdmin,NgoAdmin")]
        public async Task<IActionResult> Register(int id)
        {
            var ev = await _db.Events.Include(e => e.Registrations).FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var profile = await _db.VolunteerProfiles.FirstOrDefaultAsync(v => v.UserId == user.Id);
            if (profile == null)
            {
                profile = new VolunteerProfile { UserId = user.Id, FullName = user.Email };
                _db.VolunteerProfiles.Add(profile);
                await _db.SaveChangesAsync();
            }

            var existing = await _db.EventRegistrations.FirstOrDefaultAsync(r => r.EventId == id && r.VolunteerProfileId == profile.Id);
            if (existing != null)
            {
                TempData["Message"] = "You are already registered for this event.";
                return RedirectToAction(nameof(Index));
            }

            var confirmedCount = ev.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed);
            var status = confirmedCount < ev.Capacity ? RegistrationStatus.Confirmed : RegistrationStatus.Waitlisted;

            _db.EventRegistrations.Add(new EventRegistration
            {
                EventId = ev.Id,
                VolunteerProfileId = profile.Id,
                Status = status
            });
            await _db.SaveChangesAsync();

            TempData["Message"] = status == RegistrationStatus.Confirmed ? "Registration confirmed!" : "Event full. You are waitlisted.";
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _db.Events.Include(e=>e.Ngo)
                .Include(e=>e.Registrations).ThenInclude(r=>r.VolunteerProfile)
                .FirstOrDefaultAsync(e=>e.Id==id);
            if (ev == null) return NotFound();
            var confirmed = ev.Registrations.Count(r=>r.Status==RegistrationStatus.Confirmed);
            ViewBag.ConfirmedCount = confirmed;
            return View(ev);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Calendar()
        {
            var eventsList = await _db.Events.Select(e => new
            {
                id = e.Id,
                title = e.Title,
                start = e.StartDate,
                end = e.EndDate
            }).ToListAsync();
            return Json(eventsList);
        }
    }
}


