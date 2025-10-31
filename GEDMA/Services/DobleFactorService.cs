using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GEDMA.Models;
using GEDMA.Helpers;

namespace GEDMA.Services
{
    public class DobleFactorService
    {
        private readonly BDGEDMAEntities db;

        public DobleFactorService(BDGEDMAEntities contexto)
        {
            db = contexto;
        }

       
        public string GenerarCodigo(int usuarioId)
        {
            string codigoPlano = new Random().Next(100000, 999999).ToString();
            string hash = HashHelper.GenerarSHA256(codigoPlano);

            var codigo = new CodigoDobleFactor
            {
                UsuarioID = usuarioId,
                CodigoHash = hash,
                FechaEnvio = DateTime.Now,
                Usado = false
            };

            db.CodigoDobleFactor.Add(codigo);
            db.SaveChanges();

            return codigoPlano; 
        }

        
        public bool ValidarCodigo(int usuarioId, string codigoIngresado)
        {
            var codigoDB = db.CodigoDobleFactor
                .Where(c => c.UsuarioID == usuarioId && !c.Usado)
                .OrderByDescending(c => c.FechaEnvio)
                .FirstOrDefault();

            if (codigoDB == null) return false;

            bool dentroDeTiempo = DateTime.Now.Subtract(codigoDB.FechaEnvio).TotalMinutes <= 5;
            bool coincide = codigoDB.CodigoHash == HashHelper.GenerarSHA256(codigoIngresado);

            if (dentroDeTiempo && coincide)
            {
                codigoDB.Usado = true;
                codigoDB.FechaUso = DateTime.Now;
                db.SaveChanges();
                return true;
            }

            return false;
        }
    }
}