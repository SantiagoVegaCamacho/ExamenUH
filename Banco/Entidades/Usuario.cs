namespace Banco.Entidades
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int IdPersona { get; set; }
        public int IdRol { get; set; }
        public string Correo { get; set; }
        public bool Activo { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
        public byte[] ClaveHash { get; set; }
        public byte[] Sal { get; set; }
    }
}
