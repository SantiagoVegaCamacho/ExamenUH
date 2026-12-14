using System;
using System.Diagnostics;
using System.Web.UI;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SesionHelper.EstaAutenticado)
            {
                Response.Redirect("~/Presentacion/Inicio.aspx");
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            try
            {
                UsuarioSesion usuario = UsuarioLogica.Autenticar(txtCorreo.Text, txtClave.Text);

                if (usuario == null)
                {
                    MostrarError("Correo o contraseña incorrectos.");
                    return;
                }

                SesionHelper.Iniciar(usuario);
                Response.Redirect("~/Presentacion/Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (DatosException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MostrarError("No se pudo iniciar sesión en este momento. Intente de nuevo más tarde.");
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}
