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
    public class FrachtsController : Controller
    {
        private readonly IgelWingsDbContext _context;

        public FrachtsController(IgelWingsDbContext context)
        {
            _context = context;
        }

        // GET: Frachts
        public async Task<IActionResult> Index()
        {
            var igelWingsDbContext = _context.Frachten.Include(f => f.Kunde);
            return View(await igelWingsDbContext.ToListAsync());
        }

        // GET: Frachts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fracht = await _context.Frachten
                .Include(f => f.Kunde)
                .FirstOrDefaultAsync(m => m.FrachtID == id);
            if (fracht == null)
            {
                return NotFound();
            }

            return View(fracht);
        }

        // GET: Frachts/Create
        public IActionResult Create()
        {
            ViewData["KundeID"] = new SelectList(_context.Kunden, "KundeID", "KundeID");
            return View();
        }

        // POST: Frachts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FrachtID,Gewicht,Wert,Beschreibung,Zielort,KundeID")] Fracht fracht)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fracht);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["KundeID"] = new SelectList(_context.Kunden, "KundeID", "KundeID", fracht.KundeID);
            return View(fracht);
        }

        // GET: Frachts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fracht = await _context.Frachten.FindAsync(id);
            if (fracht == null)
            {
                return NotFound();
            }
            ViewData["KundeID"] = new SelectList(_context.Kunden, "KundeID", "KundeID", fracht.KundeID);
            return View(fracht);
        }

        // POST: Frachts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FrachtID,Gewicht,Wert,Beschreibung,Zielort,KundeID")] Fracht fracht)
        {
            if (id != fracht.FrachtID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fracht);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FrachtExists(fracht.FrachtID))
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
            ViewData["KundeID"] = new SelectList(_context.Kunden, "KundeID", "KundeID", fracht.KundeID);
            return View(fracht);
        }

        // GET: Frachts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fracht = await _context.Frachten
                .Include(f => f.Kunde)
                .FirstOrDefaultAsync(m => m.FrachtID == id);
            if (fracht == null)
            {
                return NotFound();
            }

            return View(fracht);
        }

        // POST: Frachts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fracht = await _context.Frachten.FindAsync(id);
            if (fracht != null)
            {
                _context.Frachten.Remove(fracht);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FrachtExists(int id)
        {
            return _context.Frachten.Any(e => e.FrachtID == id);
        }
    }
}
