using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using IgelWings.Models;

namespace IgelWings.Controllers
{
    public class FlugzeugsController : Controller
    {
        private readonly IgelWingsDbContext _context;

        public FlugzeugsController(IgelWingsDbContext context)
        {
            _context = context;
        }

        // GET: Flugzeugs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Flugzeuge.ToListAsync());
        }

        // GET: Flugzeugs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flugzeug = await _context.Flugzeuge
                .FirstOrDefaultAsync(m => m.FlugzeugID == id);
            if (flugzeug == null)
            {
                return NotFound();
            }

            return View(flugzeug);
        }

        // GET: Flugzeugs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Flugzeugs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FlugzeugID,Modell,Hersteller,Baujahr,Kapazitaet")] Flugzeug flugzeug)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flugzeug);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(flugzeug);
        }

        // GET: Flugzeugs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flugzeug = await _context.Flugzeuge.FindAsync(id);
            if (flugzeug == null)
            {
                return NotFound();
            }
            return View(flugzeug);
        }

        // POST: Flugzeugs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FlugzeugID,Modell,Hersteller,Baujahr,Kapazitaet")] Flugzeug flugzeug)
        {
            if (id != flugzeug.FlugzeugID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(flugzeug);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlugzeugExists(flugzeug.FlugzeugID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(flugzeug);
        }

        // GET: Flugzeugs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flugzeug = await _context.Flugzeuge
                .FirstOrDefaultAsync(m => m.FlugzeugID == id);
            if (flugzeug == null)
            {
                return NotFound();
            }

            return View(flugzeug);
        }

        // POST: Flugzeugs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flugzeug = await _context.Flugzeuge.FindAsync(id);
            if (flugzeug != null)
            {
                _context.Flugzeuge.Remove(flugzeug);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //Für wieviele Flüge ein Flugzeug eingesetzt wurde
        public async Task<IActionResult> EinsatzStatistik()
        {
            var daten = await _context.Flugzeuge
                .Select(fz => new FlugzeugEinsatzViewModel
                {
                    Modell = fz.Modell,
                    AnzahlFluege = _context.Fluege
                        .Where(f => f.FlugzeugID == fz.FlugzeugID)
                        .Count()
                })
                .ToListAsync();

            return View(daten);
        }

        private bool FlugzeugExists(int id)
        {
            return _context.Flugzeuge.Any(e => e.FlugzeugID == id);
        }
    }
}
