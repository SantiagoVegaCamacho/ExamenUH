using System;
using Banco.Entidades;

namespace Banco.Presentacion
{
    public partial class Inicio : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsuarioSesion usuario = UsuarioActual;
            lblBienvenida.Text = "Bienvenido, " + Server.HtmlEncode(usuario.NombreCompleto) + ".";
        }
    }
}
