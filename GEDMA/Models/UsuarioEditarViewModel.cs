using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;

namespace GEDMA.Models
{
    public class UsuarioEditarViewModel
    {
        public int UsuarioID { get; set; }

        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        [StringLength(11, MinimumLength = 8)]
        public string Contrasenia { get; set; }

        public int? Telefono { get; set; }

        public string Direccion { get; set; }

        [Required]
        public string NomCompleto { get; set; }

        [Required]
        public string Cedula { get; set; }

        [Required]
        public int RolID { get; set; }

        [Required]
        public int PuestoID { get; set; }

    }
}
