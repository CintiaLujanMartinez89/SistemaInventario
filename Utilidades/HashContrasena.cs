using System;
using System.Security.Cryptography;

namespace SistemaInventario.Utilidades
{
    public static class HashContrasena
    {
        private const int Iteraciones = 120000;
        private const int LongitudHash = 32;

        public static string Crear(string contrasena, out string sal)
        {
            byte[] bytesSal = new byte[16];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
            {
                generador.GetBytes(bytesSal);
            }

            sal = Convert.ToBase64String(bytesSal);
            return Convert.ToBase64String(CalcularHash(contrasena, bytesSal));
        }

        public static bool Verificar(string contrasena, string sal, string hashGuardado)
        {
            byte[] bytesSal = Convert.FromBase64String(sal);
            byte[] hashEsperado = Convert.FromBase64String(hashGuardado);
            byte[] hashCalculado = CalcularHash(contrasena, bytesSal);

            if (hashCalculado.Length != hashEsperado.Length)
            {
                return false;
            }

            int diferencia = 0;
            for (int indice = 0; indice < hashCalculado.Length; indice++)
            {
                diferencia |= hashCalculado[indice] ^ hashEsperado[indice];
            }

            return diferencia == 0;
        }

        private static byte[] CalcularHash(string contrasena, byte[] sal)
        {
            using (Rfc2898DeriveBytes derivador = new Rfc2898DeriveBytes(
                contrasena,
                sal,
                Iteraciones,
                HashAlgorithmName.SHA256))
            {
                return derivador.GetBytes(LongitudHash);
            }
        }
    }
}
