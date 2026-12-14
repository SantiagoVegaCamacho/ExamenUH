using System.Collections.Generic;

namespace Banco.Entidades
{
    public class ResultadoIntento
    {
        public Intento Intento { get; set; }
        public List<DetalleResultado> Detalle { get; set; } = new List<DetalleResultado>();
    }
}
