using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class RespuestaDatos
    {
        private static Respuesta Mapa(SqlDataReader r)
        {
            return new Respuesta
            {
                IdRespuesta = r.Valor<int>("IdRespuesta"),
                IdPregunta = r.Valor<int>("IdPregunta"),
                Texto = r.Valor<string>("Texto"),
                EsCorrecta = r.Valor<bool>("EsCorrecta")
            };
        }

        public static List<Respuesta> ListarPorPregunta(int idPregunta)
        {
            return Db.Listar<Respuesta>("usp_Respuesta_ListarPorPregunta", Mapa, Db.P("@IdPregunta", idPregunta));
        }

        public static Respuesta Obtener(int idRespuesta)
        {
            return Db.Uno<Respuesta>("usp_Respuesta_Obtener", Mapa, Db.P("@IdRespuesta", idRespuesta));
        }

        public static int Insertar(Respuesta respuesta)
        {
            return Db.Escalar<int>("usp_Respuesta_Insertar",
                Db.P("@IdPregunta", respuesta.IdPregunta),
                Db.P("@Texto", respuesta.Texto),
                Db.P("@EsCorrecta", respuesta.EsCorrecta));
        }

        public static void Actualizar(Respuesta respuesta)
        {
            Db.Ejecutar("usp_Respuesta_Actualizar",
                Db.P("@IdRespuesta", respuesta.IdRespuesta),
                Db.P("@Texto", respuesta.Texto),
                Db.P("@EsCorrecta", respuesta.EsCorrecta));
        }

        public static void Eliminar(int idRespuesta)
        {
            Db.Ejecutar("usp_Respuesta_Eliminar", Db.P("@IdRespuesta", idRespuesta));
        }
    }
}
