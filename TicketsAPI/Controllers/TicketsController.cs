using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TicketsAPI.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly TicketsDbContext _context;

        public TicketsController(TicketsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CrearTicket([FromBody] Ticket ticket)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // RF4: si es cliente, solo puede crear ticket para sí mismo
            if (userRole == "cliente")
            {
                ticket.IdUsuario = userId;
            }

            ticket.FechaCreacion = DateTime.UtcNow;
            ticket.Estado = "abierto";

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ObtenerTicketPorId), new { id = ticket.Id }, ticket);
        }


        [HttpGet]
        public async Task<IActionResult> ConsultarTickets()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            IQueryable<Ticket> query = _context.Tickets;

            // RF4: clientes solo ven sus propios tickets
            if (userRole == "cliente")
            {
                query = query.Where(t => t.IdUsuario == userId);
            }

            var tickets = await query.ToListAsync();
            return Ok(tickets);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerTicketPorId(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userRole == "cliente" && ticket.IdUsuario != userId)
                return Forbid(); // clientes solo ven sus tickets

            return Ok(ticket);
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> TicketsPorUsuario(int idUsuario)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userRole == "cliente" && idUsuario != userId)
                return Forbid();

            var tickets = await _context.Tickets.Where(t => t.IdUsuario == idUsuario).ToListAsync();
            return Ok(tickets);
        }


        [HttpPut("{id}/estado")]
        [Authorize(Roles = "agente")] // solo agentes pueden actualizar
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] string nuevoEstado)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            ticket.Estado = nuevoEstado;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/cerrar")]
        [Authorize(Roles = "agente")]
        public async Task<IActionResult> CerrarTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            ticket.Estado = "cerrado";
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
