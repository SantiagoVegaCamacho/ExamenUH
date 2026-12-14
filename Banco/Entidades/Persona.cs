namespace Banco.Entidades
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public int IdTipo { get; set; }
        public string Tipo { get; set; }
        public string NombreCompleto
        {
            get { return Nombre + " " + Apellidos; }
        }
    }
}
