namespace Banco.Entidades
{
    public class Pregunta
    {
        public int IdPregunta { get; set; }
        public string Enunciado { get; set; }
        public bool Activa { get; set; }
        public int CantRespuestas { get; set; }
        public int CantCorrectas { get; set; }
    }
}
