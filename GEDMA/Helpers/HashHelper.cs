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
        public static string GenerarSHA256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}