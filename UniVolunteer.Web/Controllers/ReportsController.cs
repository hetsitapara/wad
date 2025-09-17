using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniVolunteer.Web.Data;

namespace UniVolunteer.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin,NgoAdmin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ReportsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> PopularEvents()
        {
            var query = await _db.Events
                .Select(e => new
                {
                    e.Title,
                    Count = e.Registrations.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            return Json(new
            {
                labels = query.Select(q => q.Title).ToArray(),
                values = query.Select(q => q.Count).ToArray()
            });
        }

        [HttpGet]
        public async Task<IActionResult> ActiveVolunteers()
        {
            var query = await _db.VolunteerProfiles
                .Select(v => new
                {
                    v.FullName,
                    Count = v.Registrations.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            return Json(new
            {
                labels = query.Select(q => q.FullName ?? "Volunteer").ToArray(),
                values = query.Select(q => q.Count).ToArray()
            });
        }
    }
}


