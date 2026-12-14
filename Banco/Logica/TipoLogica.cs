using System.Collections.Generic;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    public static class TipoLogica
    {
        private const int LargoMaximoNombre = 50;

        public static List<Tipo> Listar()
        {
            return TipoDatos.Listar();
        }

        public static Tipo Obtener(int idTipo)
        {
            return TipoDatos.Obtener(idTipo);
        }

        public static void Guardar(Tipo tipo)
        {
            ValidarNombre(tipo);

            if (tipo.IdTipo == 0)
            {
                TipoDatos.Insertar(tipo);
                return;
            }

            ExigirExistente(tipo.IdTipo);
            TipoDatos.Actualizar(tipo);
        }

        // Si hay personas con este tipo, el procedimiento almacenado rechaza el borrado
        // con un mensaje claro (ValidacionException): no se borran datos en uso.
        public static void Eliminar(int idTipo)
        {
            ExigirExistente(idTipo);
            TipoDatos.Eliminar(idTipo);
        }

        private static void ValidarNombre(Tipo tipo)
        {
            string nombre = (tipo.Nombre ?? string.Empty).Trim();

            if (nombre.Length == 0)
            {
                throw new ValidacionException("El nombre del tipo es obligatorio.");
            }
            if (nombre.Length > LargoMaximoNombre)
            {
                throw new ValidacionException("El nombre del tipo no puede superar " + LargoMaximoNombre + " caracteres.");
            }
            tipo.Nombre = nombre;
        }

        private static void ExigirExistente(int idTipo)
        {
            if (TipoDatos.Obtener(idTipo) == null)
            {
                throw new ValidacionException("El tipo no existe.");
            }
        }
    }
}
