using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class RolDatos
    {
        private static Rol Mapa(SqlDataReader r)
        {
            return new Rol
            {
                IdRol = r.Valor<int>("IdRol"),
                Nombre = r.Valor<string>("Nombre")
            };
        }

        public static List<Rol> Listar()
        {
            return Db.Listar<Rol>("usp_Rol_Listar", Mapa);
        }

        public static Rol Obtener(int idRol)
        {
            return Db.Uno<Rol>("usp_Rol_Obtener", Mapa, Db.P("@IdRol", idRol));
        }

        public static int Insertar(Rol rol)
        {
            return Db.Escalar<int>("usp_Rol_Insertar", Db.P("@Nombre", rol.Nombre));
        }

        public static void Actualizar(Rol rol)
        {
            Db.Ejecutar("usp_Rol_Actualizar", Db.P("@IdRol", rol.IdRol), Db.P("@Nombre", rol.Nombre));
        }

        public static void Eliminar(int idRol)
        {
            Db.Ejecutar("usp_Rol_Eliminar", Db.P("@IdRol", idRol));
        }
    }
}
