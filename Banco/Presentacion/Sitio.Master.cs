using System;
using System.IO;
using System.Web.UI.WebControls;
using Banco.Entidades;

namespace Banco.Presentacion
{
    public partial class Sitio : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsuarioSesion usuario = SesionHelper.Usuario;

            if (usuario != null)
            {
                pnlUsuario.Visible = true;
                lblUsuario.Text = Server.HtmlEncode(usuario.NombreCompleto + " (" + usuario.Rol + ")");
                ConstruirMenu(usuario);
            }

            string mensaje = SesionHelper.TomarMensaje();
            if (!string.IsNullOrEmpty(mensaje))
            {
                lblMensaje.Text = Server.HtmlEncode(mensaje);
                lblMensaje.Visible = true;
            }
        }

        private void ConstruirMenu(UsuarioSesion usuario)
        {
            AgregarEnlace("Inicio", "~/Presentacion/Inicio.aspx");
            AgregarEnlace("Examen", "~/Presentacion/Examen.aspx");
            AgregarEnlace(usuario.EsAdministrador ? "Intentos" : "Mis intentos", "~/Presentacion/Historial.aspx");

            if (usuario.EsAdministrador)
            {
                AgregarEnlace("Roles", "~/Presentacion/Admin/Roles.aspx");
                AgregarEnlace("Tipos", "~/Presentacion/Admin/Tipos.aspx");
                AgregarEnlace("Personas", "~/Presentacion/Admin/Personas.aspx");
                AgregarEnlace("Usuarios", "~/Presentacion/Admin/Usuarios.aspx");
                AgregarEnlace("Preguntas", "~/Presentacion/Admin/Preguntas.aspx");
            }
        }

        private void AgregarEnlace(string texto, string url)
        {
            string actual = Path.GetFileName(Request.Path);
            string destino = Path.GetFileName(url);

            HyperLink enlace = new HyperLink
            {
                Text = texto,
                NavigateUrl = url,
                CssClass = string.Equals(actual, destino, StringComparison.OrdinalIgnoreCase) ? "activo" : string.Empty
            };
            phMenu.Controls.Add(enlace);
        }

        protected void lnkSalir_Click(object sender, EventArgs e)
        {
            SesionHelper.Cerrar();
            Response.Redirect("~/Presentacion/Login.aspx");
        }
    }
}
