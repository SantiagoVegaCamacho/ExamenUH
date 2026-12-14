using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class TipoDatos
    {
        private static Tipo Mapa(SqlDataReader r)
        {
            return new Tipo
            {
                IdTipo = r.Valor<int>("IdTipo"),
                Nombre = r.Valor<string>("Nombre")
            };
        }

        public static List<Tipo> Listar()
        {
            return Db.Listar<Tipo>("usp_Tipo_Listar", Mapa);
        }

        public static Tipo Obtener(int idTipo)
        {
            return Db.Uno<Tipo>("usp_Tipo_Obtener", Mapa, Db.P("@IdTipo", idTipo));
        }

        public static int Insertar(Tipo tipo)
        {
            return Db.Escalar<int>("usp_Tipo_Insertar", Db.P("@Nombre", tipo.Nombre));
        }

        public static void Actualizar(Tipo tipo)
        {
            Db.Ejecutar("usp_Tipo_Actualizar", Db.P("@IdTipo", tipo.IdTipo), Db.P("@Nombre", tipo.Nombre));
        }

        public static void Eliminar(int idTipo)
        {
            Db.Ejecutar("usp_Tipo_Eliminar", Db.P("@IdTipo", idTipo));
        }
    }
}
