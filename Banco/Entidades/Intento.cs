using System;

namespace Banco.Entidades
{
    public class Intento
    {
        public int IdIntento { get; set; }
        public int IdUsuario { get; set; }
        public string Correo { get; set; }
        public string Persona { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Estado { get; set; }
        public int? TotalPreguntas { get; set; }
        public int? Aciertos { get; set; }
        public decimal? Nota { get; set; }
    }
}
