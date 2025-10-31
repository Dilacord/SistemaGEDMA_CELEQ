using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GEDMA.Models
{
    public class DocumentoListado
    {
        public System.DateTime FechaCreacion { get; set; }
        public int UsuarioAutorID { get; set; }
        public Nullable<System.DateTime> FechaModificacion { get; set; }
        public string TituloDoc { get; set; }
        public int EstadoDocID { get; set; }
        public Nullable<bool> Urgente { get; set; }
        public virtual EstadoDocumento EstadoDocumento { get; set; }
    }
}