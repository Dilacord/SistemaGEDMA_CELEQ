using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace GEDMA.Models
{
    public class RedactarDocumento
    {
        public int DocumentoID { get; set; }
        [Required(ErrorMessage = "El título es obligatorio.")]
        public string TituloDoc { get; set; }
        public string CuerpoDoc { get; set; }
        public bool Urgente {  get; set; }
        public int TipoDocumento { get; set; }
        public HttpPostedFileBase Archivo { get; set; }
    }

    public class DocumentoListar
    {
        public int DocumentoID { get; set; }
        public string TituloDoc { get; set; }
        public string CuerpoDoc { get; set; }
        public string FormatoDoc { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public byte[] Archivo { get; set; } //(LUEGO)
    }
}