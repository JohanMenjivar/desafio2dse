namespace TicketsAPI.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estado { get; set; } // abierto, en proceso, cerrado
        public int IdUsuario { get; set; }
    }
}
