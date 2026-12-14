using System;

namespace Banco.Entidades
{
    [Serializable]
    public class UsuarioSesion
    {
        public int IdUsuario { get; set; }
        public string Correo { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }

        public bool EsAdministrador
        {
            get { return Rol == NombresRol.Administrador; }
        }
    }
}
