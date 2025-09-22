using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.Models;

namespace TicketsAPI.Controllers
{
    [ApiController]
    [Route("api/tickets")]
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
            ticket.FechaCreacion = DateTime.UtcNow;
            ticket.Estado = "abierto";
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ObtenerTicketPorId), new { id = ticket.Id }, ticket);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarTickets()
        {
            var tickets = await _context.Tickets.ToListAsync();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerTicketPorId(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> TicketsPorUsuario(int idUsuario)
        {
            var tickets = await _context.Tickets.Where(t => t.IdUsuario == idUsuario).ToListAsync();
            return Ok(tickets);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] string nuevoEstado)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            ticket.Estado = nuevoEstado;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
