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
	[Authorize(Roles = "SuperAdmin")]
	public class AdminController : Controller
	{
		private readonly ApplicationDbContext _db;
		private readonly UserManager<IdentityUser> _userManager;

		public AdminController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
		{
			_db = db;
			_userManager = userManager;
		}

		// Dashboard with simple stats for the platform owner (university)
		public async Task<IActionResult> Index()
		{
			var totalNgos = await _db.Ngos.CountAsync();
			var totalEvents = await _db.Events.CountAsync();
			var totalVolunteers = await _db.VolunteerProfiles.CountAsync();
			var totalRegistrations = await _db.EventRegistrations.CountAsync();

			ViewBag.TotalNgos = totalNgos;
			ViewBag.TotalEvents = totalEvents;
			ViewBag.TotalVolunteers = totalVolunteers;
			ViewBag.TotalRegistrations = totalRegistrations;
			return View();
		}

		// Manage NGOs (basic list and create)
		public async Task<IActionResult> Ngos()
		{
			var list = await _db.Ngos.Include(n => n.AdminUser).ToListAsync();
			return View(list);
		}

		public async Task<IActionResult> CreateNgo()
		{
			ViewBag.Users = await _userManager.Users.ToListAsync();
			return View(new Ngo());
		}

		[HttpPost]
		[HttpPost]
		public async Task<IActionResult> CreateNgo(Ngo model, string adminEmail)
		{
			var adminUser = await _userManager.FindByEmailAsync(adminEmail);
			if (adminUser == null)
			{
				ModelState.AddModelError(string.Empty, "Selected admin user not found.");
			}

			// We set AdminUserId ourselves, so remove it from model validation
			ModelState.Remove(nameof(Ngo.AdminUserId));

			if (!ModelState.IsValid)
			{
				ViewBag.Users = await _userManager.Users.ToListAsync();
				return View(model);
			}

			model.AdminUserId = adminUser!.Id;
			_db.Ngos.Add(model);
			await _db.SaveChangesAsync();

			if (!await _userManager.IsInRoleAsync(adminUser, "NgoAdmin"))
			{
				await _userManager.AddToRoleAsync(adminUser, "NgoAdmin");
			}

			return RedirectToAction(nameof(Ngos));
		}
	}
}
