using System;

namespace GEDMA.Models
{
    public static class LogBitacora
    {
        public static void AgregarActividad(int idUsuario, string modulo, DateTime fechaHora, string accion, string descripcion)
        {
            try
            {
                Bitacora bitacora = new Bitacora();
                using (BDGEDMAEntities db = new BDGEDMAEntities())
                {
                    bitacora.UsuarioID = idUsuario;
                    bitacora.Modulo = modulo;
                    bitacora.TipoAccion = accion;
                    bitacora.Descripcion = descripcion;
                    bitacora.FechaHora = fechaHora;
                    db.Bitacora.Add(bitacora);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}