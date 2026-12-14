using System;
using System.Web.UI.WebControls;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion.Admin
{
    public partial class Usuarios : PaginaAdmin
    {
        private const string TextoClaveNuevo = "Contraseña (mínimo 8 caracteres)";
        private const string TextoClaveEdicion = "Contraseña (déjela vacía para no cambiarla)";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPersonas(0);
                CargarRoles();
                CargarListado();
            }
        }

        private void CargarPersonas(int idUsuarioEnEdicion)
        {
            Intentar(() =>
            {
                ddlPersona.DataSource = UsuarioLogica.ListarPersonasDisponibles(idUsuarioEnEdicion);
                ddlPersona.DataTextField = "NombreCompleto";
                ddlPersona.DataValueField = "IdPersona";
                ddlPersona.DataBind();
                ddlPersona.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }, lblResultado, null);
        }

        private void CargarRoles()
        {
            Intentar(() =>
            {
                ddlRol.DataSource = RolLogica.Listar();
                ddlRol.DataTextField = "Nombre";
                ddlRol.DataValueField = "IdRol";
                ddlRol.DataBind();
                ddlRol.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }, lblResultado, null);
        }

        private void CargarListado()
        {
            Intentar(() =>
            {
                gvUsuarios.DataSource = UsuarioLogica.Listar();
                gvUsuarios.DataBind();
            }, lblResultado, null);
        }

        private void LimpiarFormulario()
        {
            hfIdUsuario.Value = "0";
            txtCorreo.Text = string.Empty;
            txtClave.Text = string.Empty;
            ddlRol.SelectedValue = "0";
            chkActivo.Checked = true;
            lblClave.Text = TextoClaveNuevo;
            lblTitulo.Text = "Nuevo usuario";
            CargarPersonas(0);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            int idUsuario;
            int.TryParse(hfIdUsuario.Value, out idUsuario);
            int idPersona;
            int.TryParse(ddlPersona.SelectedValue, out idPersona);
            int idRol;
            int.TryParse(ddlRol.SelectedValue, out idRol);

            Usuario usuario = new Usuario
            {
                IdUsuario = idUsuario,
                IdPersona = idPersona,
                IdRol = idRol,
                Correo = txtCorreo.Text,
                Activo = chkActivo.Checked
            };
            string clave = txtClave.Text;
            int idActual = UsuarioActual.IdUsuario;

            if (Intentar(() => UsuarioLogica.Guardar(usuario, clave, idActual), lblResultado, "El usuario se guardó correctamente."))
            {
                LimpiarFormulario();
            }
            CargarListado();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblResultado.Visible = false;
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idUsuario;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idUsuario))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Usuario usuario = null;
                if (Intentar(() => usuario = UsuarioLogica.Obtener(idUsuario), lblResultado, null))
                {
                    if (usuario == null)
                    {
                        MostrarMensaje(lblResultado, "El usuario no existe.", false);
                    }
                    else
                    {
                        CargarPersonas(usuario.IdUsuario);
                        ListItem persona = ddlPersona.Items.FindByValue(usuario.IdPersona.ToString());
                        ddlPersona.SelectedValue = persona != null ? persona.Value : "0";

                        hfIdUsuario.Value = usuario.IdUsuario.ToString();
                        txtCorreo.Text = usuario.Correo;
                        txtClave.Text = string.Empty;
                        ddlRol.SelectedValue = usuario.IdRol.ToString();
                        chkActivo.Checked = usuario.Activo;
                        lblClave.Text = TextoClaveEdicion;
                        lblTitulo.Text = "Editar usuario";
                        lblResultado.Visible = false;
                    }
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                int idActual = UsuarioActual.IdUsuario;
                if (Intentar(() => UsuarioLogica.Eliminar(idUsuario, idActual), lblResultado, "El usuario se eliminó correctamente."))
                {
                    LimpiarFormulario();
                }
                CargarListado();
            }
        }
    }
}
