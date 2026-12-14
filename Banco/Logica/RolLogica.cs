using System;
using System.Collections.Generic;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    public static class RolLogica
    {
        private const int LargoMaximoNombre = 50;

        public static List<Rol> Listar()
        {
            return RolDatos.Listar();
        }

        public static Rol Obtener(int idRol)
        {
            return RolDatos.Obtener(idRol);
        }

        public static void Guardar(Rol rol)
        {
            ValidarNombre(rol);

            if (rol.IdRol == 0)
            {
                RolDatos.Insertar(rol);
                return;
            }

            Rol actual = ObtenerModificable(rol.IdRol);
            rol.IdRol = actual.IdRol;
            RolDatos.Actualizar(rol);
        }

        public static void Eliminar(int idRol)
        {
            Rol actual = ObtenerModificable(idRol);
            RolDatos.Eliminar(actual.IdRol);
        }

        private static void ValidarNombre(Rol rol)
        {
            string nombre = (rol.Nombre ?? string.Empty).Trim();

            if (nombre.Length == 0)
            {
                throw new ValidacionException("El nombre del rol es obligatorio.");
            }
            if (nombre.Length > LargoMaximoNombre)
            {
                throw new ValidacionException("El nombre del rol no puede superar " + LargoMaximoNombre + " caracteres.");
            }
            rol.Nombre = nombre;
        }

        private static Rol ObtenerModificable(int idRol)
        {
            Rol actual = RolDatos.Obtener(idRol);

            if (actual == null)
            {
                throw new ValidacionException("El rol no existe.");
            }
            if (EsRolBase(actual.Nombre))
            {
                throw new ValidacionException("Los roles base del sistema no se pueden modificar ni eliminar.");
            }
            return actual;
        }

        private static bool EsRolBase(string nombre)
        {
            return string.Equals(nombre, NombresRol.Administrador, StringComparison.OrdinalIgnoreCase)
                || string.Equals(nombre, NombresRol.Estudiante, StringComparison.OrdinalIgnoreCase);
        }
    }
}
