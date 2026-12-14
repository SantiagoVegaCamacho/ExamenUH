using System;
using System.Security.Cryptography;

namespace Banco.Logica
{
    public static class ClaveSegura
    {
        private const int Iteraciones = 10000;
        private const int TamanoHash = 32;
        private const int TamanoSal = 16;

        public static byte[] GenerarSal()
        {
            byte[] sal = new byte[TamanoSal];
            using (RNGCryptoServiceProvider generador = new RNGCryptoServiceProvider())
            {
                generador.GetBytes(sal);
            }
            return sal;
        }

        public static byte[] CalcularHash(string clave, byte[] sal)
        {
            using (Rfc2898DeriveBytes derivador = new Rfc2898DeriveBytes(clave, sal, Iteraciones))
            {
                return derivador.GetBytes(TamanoHash);
            }
        }

        public static bool Verificar(string clave, byte[] sal, byte[] hashEsperado)
        {
            if (clave == null || sal == null || hashEsperado == null)
            {
                return false;
            }
            byte[] calculado = CalcularHash(clave, sal);
            return CompararEnTiempoConstante(calculado, hashEsperado);
        }

        private static bool CompararEnTiempoConstante(byte[] a, byte[] b)
        {
            int diferencia = a.Length ^ b.Length;
            int largo = Math.Min(a.Length, b.Length);
            for (int i = 0; i < largo; i++)
            {
                diferencia |= a[i] ^ b[i];
            }
            return diferencia == 0;
        }
    }
}
