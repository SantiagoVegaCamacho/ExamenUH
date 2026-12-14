using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class UsuarioDatos
    {
        private static Usuario MapaBasico(SqlDataReader r)
        {
            return new Usuario
            {
                IdUsuario = r.Valor<int>("IdUsuario"),
                IdPersona = r.Valor<int>("IdPersona"),
                IdRol = r.Valor<int>("IdRol"),
                Correo = r.Valor<string>("Correo"),
                Activo = r.Valor<bool>("Activo"),
                NombreCompleto = r.Valor<string>("Persona"),
                Rol = r.Valor<string>("Rol")
            };
        }

        private static Usuario MapaLogin(SqlDataReader r)
        {
            return new Usuario
            {
                IdUsuario = r.Valor<int>("IdUsuario"),
                IdRol = r.Valor<int>("IdRol"),
                Correo = r.Valor<string>("Correo"),
                Activo = r.Valor<bool>("Activo"),
                NombreCompleto = r.Valor<string>("NombreCompleto"),
                Rol = r.Valor<string>("Rol"),
                ClaveHash = r.Valor<byte[]>("ClaveHash"),
                Sal = r.Valor<byte[]>("Sal")
            };
        }

        public static List<Usuario> Listar()
        {
            return Db.Listar<Usuario>("usp_Usuario_Listar", MapaBasico);
        }

        public static Usuario Obtener(int idUsuario)
        {
            return Db.Uno<Usuario>("usp_Usuario_Obtener", MapaBasico, Db.P("@IdUsuario", idUsuario));
        }

        public static Usuario ObtenerPorCorreo(string correo)
        {
            return Db.Uno<Usuario>("usp_Usuario_ObtenerPorCorreo", MapaLogin, Db.P("@Correo", correo));
        }

        public static int Insertar(Usuario usuario)
        {
            return Db.Escalar<int>("usp_Usuario_Insertar",
                Db.P("@IdPersona", usuario.IdPersona),
                Db.P("@IdRol", usuario.IdRol),
                Db.P("@Correo", usuario.Correo),
                Db.PBin("@ClaveHash", usuario.ClaveHash, 32),
                Db.PBin("@Sal", usuario.Sal, 16));
        }

        public static void Actualizar(Usuario usuario)
        {
            Db.Ejecutar("usp_Usuario_Actualizar",
                Db.P("@IdUsuario", usuario.IdUsuario),
                Db.P("@IdPersona", usuario.IdPersona),
                Db.P("@IdRol", usuario.IdRol),
                Db.P("@Correo", usuario.Correo),
                Db.P("@Activo", usuario.Activo),
                Db.PBin("@ClaveHash", usuario.ClaveHash, 32),
                Db.PBin("@Sal", usuario.Sal, 16));
        }

        public static void Eliminar(int idUsuario)
        {
            Db.Ejecutar("usp_Usuario_Eliminar", Db.P("@IdUsuario", idUsuario));
        }
    }
}
