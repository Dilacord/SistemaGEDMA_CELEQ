using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


using System.Security.Cryptography;
using System.Text;

namespace GEDMA.Helpers
{
    public static class HashHelper
    {
        /// <summary>
        /// Genera un hash SHA256 codificado en Base64.
        /// Este es el estándar utilizado en el proyecto para contraseñas y otros hashes.
        /// </summary>
        public static string GenerarSHA256(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return Convert.ToBase64String(bytes);
            }
        }

        /// <summary>
        /// Valida si una contraseña cumple con los requisitos del sistema:
        /// - Longitud entre 8 y 11 caracteres.
        /// - Al menos una letra mayúscula.
        /// - Al menos una letra minúscula.
        /// - Al menos un número.
        /// - Al menos un carácter especial (no letra ni número).
        /// </summary>
        public static bool EsContraseniaValida(string contrasenia)
        {
            if (string.IsNullOrEmpty(contrasenia)) return false;
            if (contrasenia.Length < 8 || contrasenia.Length > 11) return false;

            bool tieneMayuscula = false;
            bool tieneMinuscula = false;
            bool tieneNumero = false;
            bool tieneEspecial = false;

            foreach (char c in contrasenia)
            {
                if (char.IsUpper(c)) tieneMayuscula = true;
                else if (char.IsLower(c)) tieneMinuscula = true;
                else if (char.IsDigit(c)) tieneNumero = true;
                else tieneEspecial = true;
            }

            return tieneMayuscula && tieneMinuscula && tieneNumero && tieneEspecial;
        }
    }
}