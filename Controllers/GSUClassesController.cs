using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MJClassRegistration.Data;
using MJClassRegistration.Models;

namespace MJClassRegistration.Controllers
{
    public class GSUClassesController : Controller
    {
        private readonly ClassRegistrationContext _context;

        public GSUClassesController(ClassRegistrationContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Classes.ToListAsync());
        }

        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("AddEdit", new GSUClass());
        }

        [HttpPost]
        public async Task<IActionResult> Add(GSUClass gsuClass)
        {
            if (ModelState.IsValid)
            {
                _context.Classes.Add(gsuClass);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "Add";
            return View("AddEdit", gsuClass);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var gsuClass = await _context.Classes.FindAsync(id);

            ViewBag.Action = "Edit";

            return View("AddEdit", gsuClass);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GSUClass gsuClass)
        {
            if (ModelState.IsValid)
            {
                _context.Update(gsuClass);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "Edit";

            return View("AddEdit", gsuClass);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var gsuClass = await _context.Classes.FindAsync(id);

            return View(gsuClass);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(GSUClass gsuClass)
        {
            _context.Classes.Remove(gsuClass);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}