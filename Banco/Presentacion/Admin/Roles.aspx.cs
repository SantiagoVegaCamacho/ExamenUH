using System;
using System.Web.UI.WebControls;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion.Admin
{
    public partial class Roles : PaginaAdmin
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarListado();
            }
        }

        private void CargarListado()
        {
            Intentar(() =>
            {
                gvRoles.DataSource = RolLogica.Listar();
                gvRoles.DataBind();
            }, lblResultado, null);
        }

        private void LimpiarFormulario()
        {
            hfIdRol.Value = "0";
            txtNombre.Text = string.Empty;
            lblTitulo.Text = "Nuevo rol";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            int idRol;
            int.TryParse(hfIdRol.Value, out idRol);

            Rol rol = new Rol { IdRol = idRol, Nombre = txtNombre.Text };

            if (Intentar(() => RolLogica.Guardar(rol), lblResultado, "El rol se guardó correctamente."))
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

        protected void gvRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idRol;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idRol))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Rol rol = null;
                if (Intentar(() => rol = RolLogica.Obtener(idRol), lblResultado, null))
                {
                    if (rol == null)
                    {
                        MostrarMensaje(lblResultado, "El rol no existe.", false);
                    }
                    else
                    {
                        hfIdRol.Value = rol.IdRol.ToString();
                        txtNombre.Text = rol.Nombre;
                        lblTitulo.Text = "Editar rol";
                        lblResultado.Visible = false;
                    }
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                if (Intentar(() => RolLogica.Eliminar(idRol), lblResultado, "El rol se eliminó correctamente."))
                {
                    LimpiarFormulario();
                }
                CargarListado();
            }
        }
    }
}
