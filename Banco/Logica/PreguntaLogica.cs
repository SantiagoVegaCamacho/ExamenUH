using System.Collections.Generic;
using System.Linq;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    public static class PreguntaLogica
    {
        private const int LargoMaximoEnunciado = 500;
        private const int MinimoRespuestas = 2;

        public static List<Pregunta> Listar()
        {
            return PreguntaDatos.Listar();
        }

        public static Pregunta Obtener(int idPregunta)
        {
            return PreguntaDatos.Obtener(idPregunta);
        }

        // Devuelve el Id de la pregunta (nuevo o existente) para que la pantalla
        // pueda seguir con sus respuestas.
        public static int Guardar(Pregunta pregunta)
        {
            ValidarEnunciado(pregunta);

            if (pregunta.IdPregunta == 0)
            {
                return PreguntaDatos.Insertar(pregunta);
            }

            ExigirExistente(pregunta.IdPregunta);
            PreguntaDatos.Actualizar(pregunta);
            return pregunta.IdPregunta;
        }

        // Si la pregunta ya fue usada en algun intento, el procedimiento almacenado
        // no la borra (se conserva el historial) y sugiere desactivarla.
        public static void Eliminar(int idPregunta)
        {
            ExigirExistente(idPregunta);
            PreguntaDatos.Eliminar(idPregunta);
        }

        // Regla: entra al examen si esta activa, tiene al menos 2 respuestas y
        // exactamente 1 correcta. (usp_Intento_Iniciar aplica la misma regla en SQL.)
        public static bool EstaLista(Pregunta pregunta)
        {
            return pregunta.Activa
                && pregunta.CantRespuestas >= MinimoRespuestas
                && pregunta.CantCorrectas == 1;
        }

        public static string DescribirEstado(int idPregunta)
        {
            Pregunta pregunta = PreguntaDatos.Obtener(idPregunta);
            if (pregunta == null)
            {
                throw new ValidacionException("La pregunta no existe.");
            }

            List<Respuesta> respuestas = RespuestaDatos.ListarPorPregunta(idPregunta);
            int correctas = respuestas.Count(r => r.EsCorrecta);

            if (!pregunta.Activa)
            {
                return "La pregunta está inactiva: no se incluirá en los exámenes.";
            }
            if (respuestas.Count < MinimoRespuestas)
            {
                return "Aún no entra al examen: necesita al menos " + MinimoRespuestas + " respuestas.";
            }
            if (correctas == 0)
            {
                return "Aún no entra al examen: marque cuál respuesta es la correcta.";
            }
            return "Lista para el examen (" + respuestas.Count + " respuestas, 1 correcta).";
        }

        private static void ValidarEnunciado(Pregunta pregunta)
        {
            string enunciado = (pregunta.Enunciado ?? string.Empty).Trim();

            if (enunciado.Length == 0)
            {
                throw new ValidacionException("El enunciado de la pregunta es obligatorio.");
            }
            if (enunciado.Length > LargoMaximoEnunciado)
            {
                throw new ValidacionException("El enunciado no puede superar " + LargoMaximoEnunciado + " caracteres.");
            }
            pregunta.Enunciado = enunciado;
        }

        private static void ExigirExistente(int idPregunta)
        {
            if (PreguntaDatos.Obtener(idPregunta) == null)
            {
                throw new ValidacionException("La pregunta no existe.");
            }
        }
    }
}
