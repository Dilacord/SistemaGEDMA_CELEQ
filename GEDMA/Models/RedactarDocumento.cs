using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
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
        public bool Urgente { get; set; }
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
        public string Estado { get; set; }

        public int UsuarioAutorID { get; set; }
    }

    public class AsignarDocumento
    {
        public int IdDocumento { get; set; }
        public List<UsuarioPermisos> UsuariosPermisos { get; set; }

        public AsignarDocumento()
        {
            UsuariosPermisos = new List<UsuarioPermisos>();
        }
    }

    public class UsuarioPermisos
    {
        public int IdUsuario {  get; set; }
        public List<int> IdsPermiso { get; set; }
    }

    public class UsuarioPermisosListar : UsuarioPermisos
    {
        public string Usuario { get; set; }
        public string Permisos { get; set; }
    }
}