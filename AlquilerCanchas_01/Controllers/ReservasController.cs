
using AlquilerCanchas.Data;
using AlquilerCanchas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Authorize]
public class ReservasController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: RESERVAS
    public async Task<IActionResult> Index(string? estadoFiltro, DateTime? fechaDesde, DateTime? fechaHasta)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var reservas = _context.Reservas
            .Include(r => r.Cancha)
            .Include(r => r.Usuario)
            .AsQueryable();

        if (!User.IsInRole("Administrador"))
        {
            reservas = reservas.Where(r => r.UsuarioId == userId);
        }

        // Filtro por estado
        if (!string.IsNullOrEmpty(estadoFiltro))
        {
            reservas = reservas.Where(r => r.Estado == estadoFiltro);
        }

        // Filtro por rango de fechas
        if (fechaDesde.HasValue)
        {
            reservas = reservas.Where(r => r.FechaHoraInicio >= fechaDesde.Value);
        }
        if (fechaHasta.HasValue)
        {
            reservas = reservas.Where(r => r.FechaHoraInicio <= fechaHasta.Value.AddDays(1));
        }

        // Pasar valores al ViewBag para mantener los filtros en la vista
        ViewBag.EstadoFiltro = estadoFiltro;
        ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
        ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");

        return View(await reservas.OrderByDescending(r => r.FechaHoraInicio).ToListAsync());
    }

    // GET: RESERVAS/Details/5
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas
            .Include(r => r.Cancha)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (reserva == null)
        {
            return NotFound();
        }

        return View(reserva);
    }

    // GET: RESERVAS/Create
    public IActionResult Create()
    {
        ViewBag.Canchas = new SelectList(_context.Canchas.Where(c => c.Activa), "Id", "Nombre");

        return View();
    }

    // POST: RESERVAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FechaHoraInicio,DuracionHoras,CanchaId")] Reserva reserva)
    {
        reserva.Estado = "Pendiente";
        reserva.UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        ModelState.Remove("Estado");
        ModelState.Remove("Cancha");
        ModelState.Remove("UsuarioId");

        if (ModelState.IsValid)
        {
            var inicioNueva = reserva.FechaHoraInicio;
            var finNueva = reserva.FechaHoraInicio.AddHours(reserva.DuracionHoras);

            var existeSuperposicion = await _context.Reservas.AnyAsync(r =>
                r.CanchaId == reserva.CanchaId &&
                inicioNueva < r.FechaHoraInicio.AddHours(r.DuracionHoras) &&
                finNueva > r.FechaHoraInicio
            );
            //validamos que la cancha no este reservada
            if (existeSuperposicion)
            {
                ModelState.AddModelError("", "La cancha ya está reservada en ese rango horario.");

                ViewBag.Canchas = new SelectList(_context.Canchas.Where(c => c.Activa), "Id", "Nombre");
                return View(reserva);
            }

            reserva.UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.Add(reserva);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Canchas = new SelectList(_context.Canchas.Where(c => c.Activa), "Id", "Nombre");
        return View(reserva);
    }

    // GET: RESERVAS/Edit/5
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }


        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva == null)
        {
            return NotFound();
        }

        ViewBag.Canchas = new SelectList(_context.Canchas.Where(c => c.Activa), "Id", "Nombre");
        return View(reserva);
    }

    // POST: RESERVAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FechaHoraInicio,DuracionHoras,CanchaId")] Reserva reserva)
    {
        if (id != reserva.Id)
        {
            return NotFound();
        }
        
        ModelState.Remove("Estado");
        ModelState.Remove("Cancha");
        ModelState.Remove("UsuarioId");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reserva);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservaExists(reserva.Id))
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

        ViewBag.Canchas = new SelectList(_context.Canchas.Where(c => c.Activa), "Id", "Nombre");
        return View(reserva);
    }

    // GET: RESERVAS/Delete/5
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (reserva == null)
        {
            return NotFound();
        }

        return View(reserva);
    }

    // POST: RESERVAS/Delete/5
    [Authorize(Roles = "Administrador")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva != null)
        {
            _context.Reservas.Remove(reserva);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    //Metodos de cambio de estado de la reserva

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Confirmar(int id)
    {
        var reserva = await _context.Reservas.FindAsync(id);

        if (reserva == null)
        {
            return NotFound();
        }

        reserva.Estado = "Confirmada";

        _context.Update(reserva);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var reserva = await _context.Reservas.FindAsync(id);

        if (reserva == null)
        {
            return NotFound();
        }

        reserva.Estado = "Cancelada";

        _context.Update(reserva);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Finalizar(int id)
    {
        var reserva = await _context.Reservas.FindAsync(id);

        if (reserva == null)
        {
            return NotFound();
        }

        reserva.Estado = "Finalizada";

        _context.Update(reserva);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    //metodo para validar si la reserva existe.

    private bool ReservaExists(int? id)
    {
        return _context.Reservas.Any(e => e.Id == id);
    }
}
