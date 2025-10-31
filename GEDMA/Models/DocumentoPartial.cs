using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GEDMA.Models
{
    [NotMapped] // Esta propiedad no se mapea a la base de datos
    public partial class Documento
    {
        public string RutaFisica { get; set; }

        // Propiedad de solo lectura para obtener la ruta completa
        public string RutaCompleta
        {
            get
            {
                return !string.IsNullOrEmpty(RutaFisica) ?
                    RutaFisica :
                    $@"C:\Temp\GEDMA\Documentos\{Archivo}"; // Ruta provisional para pruebas

            }
        }
    }
}