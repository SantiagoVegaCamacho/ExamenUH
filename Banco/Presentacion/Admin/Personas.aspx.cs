using System;
using System.Web.UI.WebControls;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion.Admin
{
    public partial class Personas : PaginaAdmin
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTipos();
                CargarListado();
            }
        }

        private void CargarTipos()
        {
            Intentar(() =>
            {
                ddlTipo.DataSource = TipoLogica.Listar();
                ddlTipo.DataTextField = "Nombre";
                ddlTipo.DataValueField = "IdTipo";
                ddlTipo.DataBind();
                ddlTipo.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }, lblResultado, null);
        }

        private void CargarListado()
        {
            Intentar(() =>
            {
                gvPersonas.DataSource = PersonaLogica.Listar();
                gvPersonas.DataBind();
            }, lblResultado, null);
        }

        private void LimpiarFormulario()
        {
            hfIdPersona.Value = "0";
            txtNombre.Text = string.Empty;
            txtApellidos.Text = string.Empty;
            ddlTipo.SelectedValue = "0";
            lblTitulo.Text = "Nueva persona";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            int idPersona;
            int.TryParse(hfIdPersona.Value, out idPersona);

            int idTipo;
            int.TryParse(ddlTipo.SelectedValue, out idTipo);

            Persona persona = new Persona
            {
                IdPersona = idPersona,
                Nombre = txtNombre.Text,
                Apellidos = txtApellidos.Text,
                IdTipo = idTipo
            };

            if (Intentar(() => PersonaLogica.Guardar(persona), lblResultado, "La persona se guardó correctamente."))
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

        protected void gvPersonas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idPersona;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idPersona))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Persona persona = null;
                if (Intentar(() => persona = PersonaLogica.Obtener(idPersona), lblResultado, null))
                {
                    if (persona == null)
                    {
                        MostrarMensaje(lblResultado, "La persona no existe.", false);
                    }
                    else
                    {
                        hfIdPersona.Value = persona.IdPersona.ToString();
                        txtNombre.Text = persona.Nombre;
                        txtApellidos.Text = persona.Apellidos;
                        ddlTipo.SelectedValue = persona.IdTipo.ToString();
                        lblTitulo.Text = "Editar persona";
                        lblResultado.Visible = false;
                    }
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                if (Intentar(() => PersonaLogica.Eliminar(idPersona), lblResultado, "La persona se eliminó correctamente."))
                {
                    LimpiarFormulario();
                }
                CargarListado();
            }
        }
    }
}
