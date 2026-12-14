using System;
using System.Web.UI.WebControls;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion.Admin
{
    public partial class Preguntas : PaginaAdmin
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarListado();
            }
        }

        private int IdPreguntaActual
        {
            get
            {
                int id;
                int.TryParse(hfIdPregunta.Value, out id);
                return id;
            }
        }

        private int IdRespuestaActual
        {
            get
            {
                int id;
                int.TryParse(hfIdRespuesta.Value, out id);
                return id;
            }
        }

        protected string TextoEstado(object elemento)
        {
            return PreguntaLogica.EstaLista((Pregunta)elemento) ? "Lista" : "Incompleta o inactiva";
        }

        // ---------------------------------------------------------------
        // Carga de datos
        // ---------------------------------------------------------------
        private void CargarListado()
        {
            Intentar(() =>
            {
                gvPreguntas.DataSource = PreguntaLogica.Listar();
                gvPreguntas.DataBind();
            }, lblResultado, null);
        }

        private void CargarRespuestas()
        {
            Intentar(() =>
            {
                gvRespuestas.DataSource = RespuestaLogica.ListarPorPregunta(IdPreguntaActual);
                gvRespuestas.DataBind();
                lblEstado.Text = Server.HtmlEncode(PreguntaLogica.DescribirEstado(IdPreguntaActual));
            }, lblResultadoRespuesta, null);
        }

        private void LimpiarPregunta()
        {
            hfIdPregunta.Value = "0";
            txtEnunciado.Text = string.Empty;
            chkActiva.Checked = true;
            lblTitulo.Text = "Nueva pregunta";
            pnlRespuestas.Visible = false;
            LimpiarRespuesta();
        }

        private void LimpiarRespuesta()
        {
            hfIdRespuesta.Value = "0";
            txtTexto.Text = string.Empty;
            chkCorrecta.Checked = false;
            lblResultadoRespuesta.Visible = false;
        }

        // ---------------------------------------------------------------
        // Pregunta (maestro)
        // ---------------------------------------------------------------
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            bool esNueva = IdPreguntaActual == 0;
            int idGuardado = 0;
            Pregunta pregunta = new Pregunta
            {
                IdPregunta = IdPreguntaActual,
                Enunciado = txtEnunciado.Text,
                Activa = chkActiva.Checked
            };

            if (Intentar(() => idGuardado = PreguntaLogica.Guardar(pregunta), lblResultado, null))
            {
                // Se queda en modo edicion para poder agregar o ajustar las respuestas.
                hfIdPregunta.Value = idGuardado.ToString();
                lblTitulo.Text = "Editar pregunta";
                pnlRespuestas.Visible = true;
                CargarRespuestas();
                MostrarMensaje(lblResultado,
                    esNueva ? "Pregunta creada. Ahora agregue sus respuestas." : "La pregunta se guardó correctamente.",
                    true);
            }
            CargarListado();
        }

        protected void btnNueva_Click(object sender, EventArgs e)
        {
            LimpiarPregunta();
            lblResultado.Visible = false;
        }

        protected void gvPreguntas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idPregunta;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idPregunta))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Pregunta pregunta = null;
                if (Intentar(() => pregunta = PreguntaLogica.Obtener(idPregunta), lblResultado, null))
                {
                    if (pregunta == null)
                    {
                        MostrarMensaje(lblResultado, "La pregunta no existe.", false);
                    }
                    else
                    {
                        hfIdPregunta.Value = pregunta.IdPregunta.ToString();
                        txtEnunciado.Text = pregunta.Enunciado;
                        chkActiva.Checked = pregunta.Activa;
                        lblTitulo.Text = "Editar pregunta";
                        pnlRespuestas.Visible = true;
                        LimpiarRespuesta();
                        CargarRespuestas();
                        lblResultado.Visible = false;
                    }
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                bool eraLaActual = idPregunta == IdPreguntaActual;
                if (Intentar(() => PreguntaLogica.Eliminar(idPregunta), lblResultado, "La pregunta se eliminó correctamente."))
                {
                    if (eraLaActual)
                    {
                        LimpiarPregunta();
                    }
                }
                CargarListado();
            }
        }

        // ---------------------------------------------------------------
        // Respuesta (detalle)
        // ---------------------------------------------------------------
        protected void btnGuardarRespuesta_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            Respuesta respuesta = new Respuesta
            {
                IdRespuesta = IdRespuestaActual,
                IdPregunta = IdPreguntaActual,
                Texto = txtTexto.Text,
                EsCorrecta = chkCorrecta.Checked
            };

            if (Intentar(() => RespuestaLogica.Guardar(respuesta), lblResultadoRespuesta, "La respuesta se guardó correctamente."))
            {
                hfIdRespuesta.Value = "0";
                txtTexto.Text = string.Empty;
                chkCorrecta.Checked = false;
            }
            CargarRespuestas();
            CargarListado();
        }

        protected void btnCancelarRespuesta_Click(object sender, EventArgs e)
        {
            LimpiarRespuesta();
        }

        protected void gvRespuestas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idRespuesta;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idRespuesta))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Respuesta respuesta = null;
                if (Intentar(() => respuesta = RespuestaLogica.Obtener(idRespuesta), lblResultadoRespuesta, null))
                {
                    if (respuesta == null || respuesta.IdPregunta != IdPreguntaActual)
                    {
                        MostrarMensaje(lblResultadoRespuesta, "La respuesta no existe.", false);
                    }
                    else
                    {
                        hfIdRespuesta.Value = respuesta.IdRespuesta.ToString();
                        txtTexto.Text = respuesta.Texto;
                        chkCorrecta.Checked = respuesta.EsCorrecta;
                        lblResultadoRespuesta.Visible = false;
                    }
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                int idPregunta = IdPreguntaActual;
                if (Intentar(() => RespuestaLogica.Eliminar(idPregunta, idRespuesta), lblResultadoRespuesta, "La respuesta se eliminó correctamente."))
                {
                    hfIdRespuesta.Value = "0";
                    txtTexto.Text = string.Empty;
                    chkCorrecta.Checked = false;
                }
                CargarRespuestas();
                CargarListado();
            }
        }
    }
}
