using System;
using System.Web.UI.WebControls;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion.Admin
{
    public partial class Tipos : PaginaAdmin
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
                gvTipos.DataSource = TipoLogica.Listar();
                gvTipos.DataBind();
            }, lblResultado, null);
        }

        private void LimpiarFormulario()
        {
            hfIdTipo.Value = "0";
            txtNombre.Text = string.Empty;
            lblTitulo.Text = "Nuevo tipo";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            int idTipo;
            int.TryParse(hfIdTipo.Value, out idTipo);

            Tipo tipo = new Tipo { IdTipo = idTipo, Nombre = txtNombre.Text };

            if (Intentar(() => TipoLogica.Guardar(tipo), lblResultado, "El tipo se guardó correctamente."))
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

        protected void gvTipos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idTipo;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idTipo))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Tipo tipo = null;
                if (Intentar(() => tipo = TipoLogica.Obtener(idTipo), lblResultado, null))
                {
                    if (tipo == null)
                    {
                        MostrarMensaje(lblResultado, "El tipo no existe.", false);
                    }
                    else
                    {
                        hfIdTipo.Value = tipo.IdTipo.ToString();
                        txtNombre.Text = tipo.Nombre;
                        lblTitulo.Text = "Editar tipo";
                        lblResultado.Visible = false;
                    }
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                if (Intentar(() => TipoLogica.Eliminar(idTipo), lblResultado, "El tipo se eliminó correctamente."))
                {
                    LimpiarFormulario();
                }
                CargarListado();
            }
        }
    }
}
