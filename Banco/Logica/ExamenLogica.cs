using System;
using System.Collections.Generic;
using System.Linq;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    // Reglas del examen: iniciar, responder, calificar y decidir si aprueba.
    // Esta clase NO guarda estado entre llamadas: todo vive en la base de datos
    // (Intento / IntentoRespuesta), por eso dos usuarios no se afectan entre si.
    public static class ExamenLogica
    {
        // Escala de la nota: 0 a 100.
        private const decimal NotaMaxima = 100m;

        // Nota minima para aprobar (decision de diseno; cambiar aqui si el docente indica otra).
        public const decimal NotaMinimaAprobacion = 70m;

        // El orden de las preguntas se fija al iniciar el intento.
        private const bool OrdenAleatorio = false;

        private const string EstadoEnCurso = "EnCurso";

        // Crea un intento nuevo o devuelve el que el usuario ya tiene en curso
        // (recargar la pagina no duplica intentos).
        public static int IniciarOContinuar(int idUsuario)
        {
            return IntentoDatos.Iniciar(idUsuario, OrdenAleatorio);
        }

        public static PreguntaIntento ObtenerPregunta(int idIntento, int idUsuario, int orden)
        {
            PreguntaIntento pregunta = IntentoDatos.ObtenerPregunta(idIntento, idUsuario, orden);
            if (pregunta == null)
            {
                throw new ValidacionException("La pregunta solicitada no existe en este examen.");
            }
            return pregunta;
        }

        // Guarda o cambia la opcion elegida. La BD valida que el intento sea del usuario,
        // que siga en curso y que la opcion pertenezca a esa pregunta.
        public static void GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int idRespuesta)
        {
            IntentoDatos.GuardarRespuesta(idIntento, idUsuario, idPregunta, idRespuesta);
        }

        public static int ContarSinResponder(int idIntento, int idUsuario)
        {
            return IntentoDatos.ObtenerParaCalificar(idIntento, idUsuario)
                .Count(d => !d.IdRespuestaElegida.HasValue);
        }

        // Califica con los datos de la BD (nunca con lo que envia el navegador),
        // guarda la nota en el intento y lo cierra. Solo funciona una vez por intento.
        public static int Finalizar(int idIntento, int idUsuario)
        {
            List<DatoCalificacion> datos = IntentoDatos.ObtenerParaCalificar(idIntento, idUsuario);
            if (datos.Count == 0)
            {
                throw new ValidacionException("El examen no tiene preguntas.");
            }

            int aciertos = datos.Count(d => d.IdRespuestaElegida.HasValue
                                         && d.IdRespuestaElegida.Value == d.IdRespuestaCorrecta);
            decimal nota = CalcularNota(datos.Count, aciertos);

            IntentoDatos.Finalizar(idIntento, idUsuario, datos.Count, aciertos, nota);
            return idIntento;
        }

        // Nota en escala 0-100 con 2 decimales. Sin responder cuenta como incorrecta.
        public static decimal CalcularNota(int totalPreguntas, int aciertos)
        {
            if (totalPreguntas <= 0)
            {
                throw new ValidacionException("El examen no tiene preguntas.");
            }
            if (aciertos < 0 || aciertos > totalPreguntas)
            {
                throw new ValidacionException("La cantidad de aciertos no es válida.");
            }
            return Math.Round(aciertos * NotaMaxima / totalPreguntas, 2);
        }

        public static bool Aprobo(decimal nota)
        {
            return nota >= NotaMinimaAprobacion;
        }

        // El estudiante solo ve sus intentos; el administrador, cualquiera.
        // Lo valida el procedimiento almacenado con estos dos datos.
        public static ResultadoIntento ObtenerResultado(int idIntento, UsuarioSesion usuario)
        {
            return IntentoDatos.ObtenerResultado(idIntento, usuario.IdUsuario, usuario.EsAdministrador);
        }

        // Historial: el estudiante solo ve sus intentos; el administrador ve los de todos.
        // La regla se aplica aqui (no en la pagina) para que no dependa de la pantalla.
        public static List<Intento> ListarHistorial(UsuarioSesion usuario)
        {
            return usuario.EsAdministrador
                ? IntentoDatos.HistorialTodos()
                : IntentoDatos.HistorialUsuario(usuario.IdUsuario);
        }

        // Solo se puede continuar un intento propio que siga en curso.
        // (Examen.aspx siempre continua el intento del usuario que esta conectado.)
        public static bool PuedeContinuar(Intento intento, UsuarioSesion usuario)
        {
            if (intento.Estado != EstadoEnCurso)
            {
                return false;
            }
            if (!usuario.EsAdministrador)
            {
                return true;
            }
            return string.Equals(intento.Correo, usuario.Correo, StringComparison.OrdinalIgnoreCase);
        }

        public static List<DetalleResultado> ObtenerFalladas(ResultadoIntento resultado)
        {
            return resultado.Detalle.Where(d => !d.Acerto).ToList();
        }
    }
}
