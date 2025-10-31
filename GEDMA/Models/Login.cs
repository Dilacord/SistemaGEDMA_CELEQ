using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace GEDMA.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Ingrese su usuario (cédula).")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name  = "Contraseña")]
        public string Contrasenia { get; set; }
    }
}