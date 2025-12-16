using ExercitiuLaborator12.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExercitiuLaborator12.Controllers
{
    public class MembershipsController : Controller
    {

        private readonly AppDbContext context;

        public MembershipsController(AppDbContext contextt)
        {
            context = contextt;
        }


        public IActionResult Index()
        {
            var memberships = context.Memberships
                                    .Include(m => m.Gym)
                                    .ToList();

            return View(memberships);
        }
        public IActionResult New()
        {
            ViewBag.Gyms = new SelectList(context.Gyms, "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult New(Membership membership)
        {
            if (ModelState.IsValid)
            {
                membership.Date = DateTime.Now;

                context.Memberships.Add(membership);
                context.SaveChanges();

                return RedirectToAction("Index");
            }

            
            ViewBag.Gyms = new SelectList(context.Gyms, "Id", "Name");
            return View(membership);
        }
    }
}
