using System;
using System.Data;

namespace Banco.Datos
{
    internal static class ExtensionesReader
    {
        public static T Valor<T>(this IDataRecord registro, string columna)
        {
            object valor = registro[columna];
            if (valor == null || valor == DBNull.Value)
            {
                return default(T);
            }
            Type tipo = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T)Convert.ChangeType(valor, tipo);
        }
    }
}
