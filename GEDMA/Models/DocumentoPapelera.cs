using System;


namespace GEDMA.Models
{
    public class DocumentoPapeleraListar
    {
        public int DocumentoID { get; set; }
        public string TituloDoc { get; set; }
        public string CuerpoDoc { get; set; }
        public string FormatoDoc { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaEliminacion { get; set; }
        public string MotivoEliminacion { get; set; }
        public string EstadoActual { get; set; }
        public int DiasRestantesRetencion { get; set; }
    }
}