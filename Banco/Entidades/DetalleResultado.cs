namespace Banco.Entidades
{
    public class DetalleResultado
    {
        public int Orden { get; set; }
        public string Enunciado { get; set; }
        public string RespuestaElegida { get; set; }
        public string RespuestaCorrecta { get; set; }
        public bool Acerto { get; set; }
    }
}
