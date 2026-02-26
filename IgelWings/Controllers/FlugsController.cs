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
    public class FlugsController : Controller
    {
        private readonly IgelWingsDbContext _context;

        public FlugsController(IgelWingsDbContext context)
        {
            _context = context;
        }

        // GET: Flugs
        public async Task<IActionResult> Index()
        {
            var igelWingsDbContext = _context.Fluege.Include(f => f.CoPilot).Include(f => f.Flugzeug).Include(f => f.Kapitaen);
            return View(await igelWingsDbContext.ToListAsync());
        }

        // GET: Flugs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flug = await _context.Fluege
                .Include(f => f.CoPilot)
                .Include(f => f.Flugzeug)
                .Include(f => f.Kapitaen)
                .FirstOrDefaultAsync(m => m.FlugID == id);
            if (flug == null)
            {
                return NotFound();
            }

            return View(flug);
        }

        // GET: Flugs/Create
        public IActionResult Create()
        {
            ViewData["CoPilotID"] = new SelectList(_context.Piloten, "PilotID", "PilotID");
            ViewData["FlugzeugID"] = new SelectList(_context.Flugzeuge, "FlugzeugID", "FlugzeugID");
            ViewData["KapitaenID"] = new SelectList(_context.Piloten, "PilotID", "PilotID");
            return View();
        }

        // POST: Flugs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FlugID,AbflugDatum,AbflugOrt,ZielOrt,FlugDauer,FlugzeugID,KapitaenID,CoPilotID")] Flug flug)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flug);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoPilotID"] = new SelectList(_context.Piloten, "PilotID", "PilotID", flug.CoPilotID);
            ViewData["FlugzeugID"] = new SelectList(_context.Flugzeuge, "FlugzeugID", "FlugzeugID", flug.FlugzeugID);
            ViewData["KapitaenID"] = new SelectList(_context.Piloten, "PilotID", "PilotID", flug.KapitaenID);
            return View(flug);
        }

        // GET: Flugs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flug = await _context.Fluege.FindAsync(id);
            if (flug == null)
            {
                return NotFound();
            }
            ViewData["CoPilotID"] = new SelectList(_context.Piloten, "PilotID", "PilotID", flug.CoPilotID);
            ViewData["FlugzeugID"] = new SelectList(_context.Flugzeuge, "FlugzeugID", "FlugzeugID", flug.FlugzeugID);
            ViewData["KapitaenID"] = new SelectList(_context.Piloten, "PilotID", "PilotID", flug.KapitaenID);
            return View(flug);
        }

        // POST: Flugs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FlugID,AbflugDatum,AbflugOrt,ZielOrt,FlugDauer,FlugzeugID,KapitaenID,CoPilotID")] Flug flug)
        {
            if (id != flug.FlugID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(flug);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlugExists(flug.FlugID))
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
            ViewData["CoPilotID"] = new SelectList(_context.Piloten, "PilotID", "PilotID", flug.CoPilotID);
            ViewData["FlugzeugID"] = new SelectList(_context.Flugzeuge, "FlugzeugID", "FlugzeugID", flug.FlugzeugID);
            ViewData["KapitaenID"] = new SelectList(_context.Piloten, "PilotID", "PilotID", flug.KapitaenID);
            return View(flug);
        }

        // GET: Flugs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flug = await _context.Fluege
                .Include(f => f.CoPilot)
                .Include(f => f.Flugzeug)
                .Include(f => f.Kapitaen)
                .FirstOrDefaultAsync(m => m.FlugID == id);
            if (flug == null)
            {
                return NotFound();
            }

            return View(flug);
        }

        // POST: Flugs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flug = await _context.Fluege.FindAsync(id);
            if (flug != null)
            {
                _context.Fluege.Remove(flug);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //Neue Aktion Welche Flugzeuge von welchen Piloten bereits benutzt worden sind
        public async Task<IActionResult> FlugzeugeProPilot()
        {
            var daten = await _context.Fluege
                .Include(f => f.Flugzeug)
                .Include(f => f.Kapitaen)
                .Include(f => f.CoPilot)
                .ToListAsync();

            var liste = daten.SelectMany(f => new[]
            {
        new
        {
            Pilot = f.Kapitaen.Vorname + " " + f.Kapitaen.Nachname,
            Rolle = "Kapitän",
            Flugzeug = f.Flugzeug.Modell,
            //Flugnummer = f.Flugnummer,
            Datum = f.AbflugDatum
        },
        new
        {
            Pilot = f.CoPilot.Vorname + " " + f.CoPilot.Nachname,
            Rolle = "CoPilot",
            Flugzeug = f.Flugzeug.Modell,
           // Flugnummer = f.Flugnummer,
            Datum = f.AbflugDatum
        }
    });

            return View(liste);
        }

        //Namen und Vornamen der beiden Piloten zeigen
        public async Task<IActionResult> PilotenProFlug()
        {
            var daten = await _context.Fluege
                .Include(f => f.Kapitaen)
                .Include(f => f.CoPilot)
                .Select(f => new FlugPilotViewModel
                {
                    FlugID = f.FlugID,
                    AbflugOrt = f.AbflugOrt,
                    ZielOrt = f.ZielOrt,
                    KapitaenName = f.Kapitaen.Vorname + " " + f.Kapitaen.Nachname,
                    CoPilotName = f.CoPilot.Vorname + " " + f.CoPilot.Nachname
                })
                .ToListAsync();

            return View(daten);
        }


        private bool FlugExists(int id)
        {
            return _context.Fluege.Any(e => e.FlugID == id);
        }
    }
}
