using System.Collections.Generic;

namespace Banco.Entidades
{
    public class PreguntaIntento
    {
        public int Orden { get; set; }
        public int TotalPreguntas { get; set; }
        public int IdPregunta { get; set; }
        public string Enunciado { get; set; }
        public int? IdRespuestaElegida { get; set; }
        public List<Respuesta> Opciones { get; set; } = new List<Respuesta>();
    }
}
