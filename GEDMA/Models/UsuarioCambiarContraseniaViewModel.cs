using Microsoft.Owin;
using Owin;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

[assembly: OwinStartup(typeof(GEDMA.Models.UsuarioCambiarContraseniaViewModel))]

namespace GEDMA.Models
{
    public class UsuarioCambiarContraseniaViewModel
    {
       public int UsuarioID { get; set; }

        [Required]
        [StringLength(11,MinimumLength = 8)]
        public string Contrasenia { get; set; }
    }
}
