using System.Collections.Generic;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    public static class IntentoDatos
    {
        private static Intento MapaHistorialUsuario(SqlDataReader r)
        {
            return new Intento
            {
                IdIntento = r.Valor<int>("IdIntento"),
                FechaInicio = r.Valor<System.DateTime>("FechaInicio"),
                FechaFin = r.Valor<System.DateTime?>("FechaFin"),
                Estado = r.Valor<string>("Estado"),
                TotalPreguntas = r.Valor<int?>("TotalPreguntas"),
                Aciertos = r.Valor<int?>("Aciertos"),
                Nota = r.Valor<decimal?>("Nota")
            };
        }

        private static Intento MapaHistorialTodos(SqlDataReader r)
        {
            Intento intento = MapaHistorialUsuario(r);
            intento.Correo = r.Valor<string>("Correo");
            intento.Persona = r.Valor<string>("Persona");
            return intento;
        }

        public static int Iniciar(int idUsuario, bool aleatorio)
        {
            return Db.Escalar<int>("usp_Intento_Iniciar",
                Db.P("@IdUsuario", idUsuario),
                Db.P("@Aleatorio", aleatorio));
        }

        public static PreguntaIntento ObtenerPregunta(int idIntento, int idUsuario, int orden)
        {
            PreguntaIntento resultado = null;
            Db.Leer("usp_Intento_ObtenerPregunta", lector =>
            {
                if (lector.Read())
                {
                    resultado = new PreguntaIntento
                    {
                        Orden = lector.Valor<int>("Orden"),
                        TotalPreguntas = lector.Valor<int>("TotalPreguntas"),
                        IdPregunta = lector.Valor<int>("IdPregunta"),
                        Enunciado = lector.Valor<string>("Enunciado"),
                        IdRespuestaElegida = lector.Valor<int?>("IdRespuestaElegida")
                    };
                }
                if (resultado != null && lector.NextResult())
                {
                    while (lector.Read())
                    {
                        resultado.Opciones.Add(new Respuesta
                        {
                            IdRespuesta = lector.Valor<int>("IdRespuesta"),
                            IdPregunta = resultado.IdPregunta,
                            Texto = lector.Valor<string>("Texto")
                        });
                    }
                }
            },
            Db.P("@IdIntento", idIntento),
            Db.P("@IdUsuario", idUsuario),
            Db.P("@Orden", orden));
            return resultado;
        }

        public static void GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int idRespuesta)
        {
            Db.Ejecutar("usp_Intento_GuardarRespuesta",
                Db.P("@IdIntento", idIntento),
                Db.P("@IdUsuario", idUsuario),
                Db.P("@IdPregunta", idPregunta),
                Db.P("@IdRespuesta", idRespuesta));
        }

        public static List<DatoCalificacion> ObtenerParaCalificar(int idIntento, int idUsuario)
        {
            return Db.Listar<DatoCalificacion>("usp_Intento_ObtenerParaCalificar",
                r => new DatoCalificacion
                {
                    IdPregunta = r.Valor<int>("IdPregunta"),
                    IdRespuestaElegida = r.Valor<int?>("IdRespuestaElegida"),
                    IdRespuestaCorrecta = r.Valor<int>("IdRespuestaCorrecta")
                },
                Db.P("@IdIntento", idIntento),
                Db.P("@IdUsuario", idUsuario));
        }

        public static void Finalizar(int idIntento, int idUsuario, int totalPreguntas, int aciertos, decimal nota)
        {
            Db.Ejecutar("usp_Intento_Finalizar",
                Db.P("@IdIntento", idIntento),
                Db.P("@IdUsuario", idUsuario),
                Db.P("@TotalPreguntas", totalPreguntas),
                Db.P("@Aciertos", aciertos),
                Db.PDec("@Nota", nota, 5, 2));
        }

        public static ResultadoIntento ObtenerResultado(int idIntento, int idUsuario, bool esAdmin)
        {
            ResultadoIntento resultado = new ResultadoIntento();
            Db.Leer("usp_Intento_ObtenerResultado", lector =>
            {
                if (lector.Read())
                {
                    resultado.Intento = new Intento
                    {
                        IdIntento = lector.Valor<int>("IdIntento"),
                        IdUsuario = lector.Valor<int>("IdUsuario"),
                        Persona = lector.Valor<string>("Persona"),
                        FechaInicio = lector.Valor<System.DateTime>("FechaInicio"),
                        FechaFin = lector.Valor<System.DateTime?>("FechaFin"),
                        Estado = "Finalizado",
                        TotalPreguntas = lector.Valor<int?>("TotalPreguntas"),
                        Aciertos = lector.Valor<int?>("Aciertos"),
                        Nota = lector.Valor<decimal?>("Nota")
                    };
                }
                if (lector.NextResult())
                {
                    while (lector.Read())
                    {
                        resultado.Detalle.Add(new DetalleResultado
                        {
                            Orden = lector.Valor<int>("Orden"),
                            Enunciado = lector.Valor<string>("Enunciado"),
                            RespuestaElegida = lector.Valor<string>("RespuestaElegida"),
                            RespuestaCorrecta = lector.Valor<string>("RespuestaCorrecta"),
                            Acerto = lector.Valor<bool>("Acerto")
                        });
                    }
                }
            },
            Db.P("@IdIntento", idIntento),
            Db.P("@IdUsuario", idUsuario),
            Db.P("@EsAdmin", esAdmin));
            return resultado;
        }

        public static List<Intento> HistorialUsuario(int idUsuario)
        {
            return Db.Listar<Intento>("usp_Intento_HistorialUsuario", MapaHistorialUsuario, Db.P("@IdUsuario", idUsuario));
        }

        public static List<Intento> HistorialTodos()
        {
            return Db.Listar<Intento>("usp_Intento_HistorialTodos", MapaHistorialTodos);
        }
    }
}
