using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class PreguntaDatos
    {
        private static Pregunta MapaLista(SqlDataReader r)
        {
            return new Pregunta
            {
                IdPregunta = r.Valor<int>("IdPregunta"),
                Enunciado = r.Valor<string>("Enunciado"),
                Activa = r.Valor<bool>("Activa"),
                CantRespuestas = r.Valor<int>("CantRespuestas"),
                CantCorrectas = r.Valor<int>("CantCorrectas")
            };
        }

        private static Pregunta MapaDetalle(SqlDataReader r)
        {
            return new Pregunta
            {
                IdPregunta = r.Valor<int>("IdPregunta"),
                Enunciado = r.Valor<string>("Enunciado"),
                Activa = r.Valor<bool>("Activa")
            };
        }

        public static List<Pregunta> Listar()
        {
            return Db.Listar<Pregunta>("usp_Pregunta_Listar", MapaLista);
        }

        public static Pregunta Obtener(int idPregunta)
        {
            return Db.Uno<Pregunta>("usp_Pregunta_Obtener", MapaDetalle, Db.P("@IdPregunta", idPregunta));
        }

        public static int Insertar(Pregunta pregunta)
        {
            return Db.Escalar<int>("usp_Pregunta_Insertar",
                Db.P("@Enunciado", pregunta.Enunciado),
                Db.P("@Activa", pregunta.Activa));
        }

        public static void Actualizar(Pregunta pregunta)
        {
            Db.Ejecutar("usp_Pregunta_Actualizar",
                Db.P("@IdPregunta", pregunta.IdPregunta),
                Db.P("@Enunciado", pregunta.Enunciado),
                Db.P("@Activa", pregunta.Activa));
        }

        public static void Eliminar(int idPregunta)
        {
            Db.Ejecutar("usp_Pregunta_Eliminar", Db.P("@IdPregunta", idPregunta));
        }
    }
}
