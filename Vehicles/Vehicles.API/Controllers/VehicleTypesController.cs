
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vehicles.API.Data.Entities;
using Vehicles.API.Data;

public class VehicleTypesController : Controller
{
    private readonly DataContext _context;

    public VehicleTypesController(DataContext context)
    {
        _context = context;
    }

    // GET: VEHICLETYPES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.VehicleTypes.ToListAsync());
    }

    // GET: VEHICLETYPES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicletype = await _context.VehicleTypes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vehicletype == null)
        {
            return NotFound();
        }

        return View(vehicletype);
    }

    // GET: VEHICLETYPES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VEHICLETYPES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Description")] VehicleType vehicletype)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vehicletype);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(vehicletype);
    }

    // GET: VEHICLETYPES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicletype = await _context.VehicleTypes.FindAsync(id);
        if (vehicletype == null)
        {
            return NotFound();
        }
        return View(vehicletype);
    }

    // POST: VEHICLETYPES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Description")] VehicleType vehicletype)
    {
        if (id != vehicletype.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vehicletype);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehicleTypeExists(vehicletype.Id))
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
        return View(vehicletype);
    }

    // GET: VEHICLETYPES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicletype = await _context.VehicleTypes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vehicletype == null)
        {
            return NotFound();
        }

        return View(vehicletype);
    }

    // POST: VEHICLETYPES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var vehicletype = await _context.VehicleTypes.FindAsync(id);
        if (vehicletype != null)
        {
            _context.VehicleTypes.Remove(vehicletype);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VehicleTypeExists(int? id)
    {
        return _context.VehicleTypes.Any(e => e.Id == id);
    }
}
