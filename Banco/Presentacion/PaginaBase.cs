using System;
using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.Entidades;

namespace Banco.Presentacion
{
    public class PaginaBase : Page
    {
        protected virtual string RolRequerido
        {
            get { return null; }
        }

        protected UsuarioSesion UsuarioActual
        {
            get { return SesionHelper.Usuario; }
        }

        protected override void OnInit(EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (!SesionHelper.EstaAutenticado)
            {
                Response.Redirect("~/Presentacion/Login.aspx", true);
            }
            else if (RolRequerido != null && UsuarioActual.Rol != RolRequerido)
            {
                SesionHelper.PonerMensaje("No tiene permiso para ver esa página.");
                Response.Redirect("~/Presentacion/Inicio.aspx", true);
            }

            // Anti-CSRF: el ViewState queda ligado a la sesion de este usuario. Un formulario
            // armado en otro sitio (o por otro usuario) no pasa la validacion del ViewState.
            // Aqui ya hay sesion valida: si no la hubiera, arriba se redirigio al login.
            ViewStateUserKey = Session.SessionID;

            base.OnInit(e);
        }

        protected bool Intentar(Action accion, Label etiqueta, string mensajeExito)
        {
            try
            {
                accion();
                if (mensajeExito != null)
                {
                    MostrarMensaje(etiqueta, mensajeExito, true);
                }
                return true;
            }
            catch (ValidacionException ex)
            {
                MostrarMensaje(etiqueta, ex.Message, false);
            }
            catch (DatosException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MostrarMensaje(etiqueta, "Ocurrió un error al acceder a los datos. Intente de nuevo.", false);
            }
            return false;
        }

        protected void MostrarMensaje(Label etiqueta, string mensaje, bool exito)
        {
            etiqueta.Text = Server.HtmlEncode(mensaje);
            etiqueta.CssClass = exito ? "exito" : "error";
            etiqueta.Visible = true;
        }
    }
}
