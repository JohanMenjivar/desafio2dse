using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UsuariosAPI.Models
{


    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = string.Empty;  // "cliente" o "agente"

        // Relación opcional con tickets para referencia, no gestionada aquí directamente,
        // sirve para facilitar consultas si se implementa navegación.
        // Si prefieres, quita esta propiedad para separarlo totalmente.
    }

    // Ticket modelo como referencia para EF por la relación

}
