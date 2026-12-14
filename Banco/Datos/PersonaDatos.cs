using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class PersonaDatos
    {
        private static Persona Mapa(SqlDataReader r)
        {
            return new Persona
            {
                IdPersona = r.Valor<int>("IdPersona"),
                Nombre = r.Valor<string>("Nombre"),
                Apellidos = r.Valor<string>("Apellidos"),
                IdTipo = r.Valor<int>("IdTipo"),
                Tipo = r.Valor<string>("Tipo")
            };
        }

        public static List<Persona> Listar()
        {
            return Db.Listar<Persona>("usp_Persona_Listar", Mapa);
        }

        public static Persona Obtener(int idPersona)
        {
            return Db.Uno<Persona>("usp_Persona_Obtener", Mapa, Db.P("@IdPersona", idPersona));
        }

        public static int Insertar(Persona persona)
        {
            return Db.Escalar<int>("usp_Persona_Insertar",
                Db.P("@Nombre", persona.Nombre),
                Db.P("@Apellidos", persona.Apellidos),
                Db.P("@IdTipo", persona.IdTipo));
        }

        public static void Actualizar(Persona persona)
        {
            Db.Ejecutar("usp_Persona_Actualizar",
                Db.P("@IdPersona", persona.IdPersona),
                Db.P("@Nombre", persona.Nombre),
                Db.P("@Apellidos", persona.Apellidos),
                Db.P("@IdTipo", persona.IdTipo));
        }

        public static void Eliminar(int idPersona)
        {
            Db.Ejecutar("usp_Persona_Eliminar", Db.P("@IdPersona", idPersona));
        }
    }
}
