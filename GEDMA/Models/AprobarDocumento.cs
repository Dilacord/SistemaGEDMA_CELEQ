using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GEDMA.Models
{
    public class AprobarDocumento
    {
        public int DocumentoID { get; set; }

        public string TituloDoc { get; set; }
        public string CuerpoDoc { get; set; }
        public string FormatoDoc { get; set; }

        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }

        public string Estado { get; set; }

        public int UsuarioAutorID { get; set; }

        public string Autor { get; set; }
    }
}