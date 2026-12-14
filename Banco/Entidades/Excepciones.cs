using System;

namespace Banco.Entidades
{
    public class ValidacionException : Exception
    {
        public ValidacionException(string mensaje) : base(mensaje)
        {
        }
    }

    public class DatosException : Exception
    {
        public DatosException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
