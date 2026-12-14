using System;
using System.Collections.Generic;
using System.Linq;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    public static class RespuestaLogica
    {
        private const int LargoMaximoTexto = 300;

        public static List<Respuesta> ListarPorPregunta(int idPregunta)
        {
            return RespuestaDatos.ListarPorPregunta(idPregunta);
        }

        public static Respuesta Obtener(int idRespuesta)
        {
            return RespuestaDatos.Obtener(idRespuesta);
        }

        public static void Guardar(Respuesta respuesta)
        {
            ValidarTexto(respuesta);

            if (PreguntaDatos.Obtener(respuesta.IdPregunta) == null)
            {
                throw new ValidacionException("La pregunta no existe.");
            }

            // Las demás respuestas de la misma pregunta (se excluye la que se edita).
            List<Respuesta> otras = RespuestaDatos.ListarPorPregunta(respuesta.IdPregunta)
                .Where(r => r.IdRespuesta != respuesta.IdRespuesta)
                .ToList();

            if (otras.Any(r => string.Equals(r.Texto, respuesta.Texto, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ValidacionException("Ya existe una respuesta con ese texto en esta pregunta.");
            }
            if (respuesta.EsCorrecta && otras.Any(r => r.EsCorrecta))
            {
                throw new ValidacionException("La pregunta ya tiene una respuesta correcta. Solo puede haber una.");
            }

            if (respuesta.IdRespuesta == 0)
            {
                RespuestaDatos.Insertar(respuesta);
                return;
            }

            Respuesta existente = RespuestaDatos.Obtener(respuesta.IdRespuesta);
            if (existente == null)
            {
                throw new ValidacionException("La respuesta no existe.");
            }
            if (existente.IdPregunta != respuesta.IdPregunta)
            {
                throw new ValidacionException("La respuesta no pertenece a esta pregunta.");
            }
            RespuestaDatos.Actualizar(respuesta);
        }

        // Si la respuesta ya fue elegida en algun intento, el procedimiento almacenado
        // rechaza el borrado para no alterar el historial.
        public static void Eliminar(int idPregunta, int idRespuesta)
        {
            Respuesta existente = RespuestaDatos.Obtener(idRespuesta);
            if (existente == null)
            {
                throw new ValidacionException("La respuesta no existe.");
            }
            if (existente.IdPregunta != idPregunta)
            {
                throw new ValidacionException("La respuesta no pertenece a esta pregunta.");
            }
            RespuestaDatos.Eliminar(idRespuesta);
        }

        private static void ValidarTexto(Respuesta respuesta)
        {
            string texto = (respuesta.Texto ?? string.Empty).Trim();

            if (texto.Length == 0)
            {
                throw new ValidacionException("El texto de la respuesta es obligatorio.");
            }
            if (texto.Length > LargoMaximoTexto)
            {
                throw new ValidacionException("El texto de la respuesta no puede superar " + LargoMaximoTexto + " caracteres.");
            }
            respuesta.Texto = texto;
        }
    }
}
