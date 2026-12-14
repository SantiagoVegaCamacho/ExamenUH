using System;
using System.Web.UI.WebControls;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion
{
    public partial class Examen : PaginaBase
    {
        // Estado de esta pagina para ESTE usuario. Va en el ViewState (firmado por
        // ASP.NET, el usuario no puede modificarlo) y nunca en variables static.
        private int IdIntento
        {
            get { return (int)(ViewState["IdIntento"] ?? 0); }
            set { ViewState["IdIntento"] = value; }
        }

        private int Orden
        {
            get { return (int)(ViewState["Orden"] ?? 1); }
            set { ViewState["Orden"] = value; }
        }

        private int IdPreguntaActual
        {
            get { return (int)(ViewState["IdPregunta"] ?? 0); }
            set { ViewState["IdPregunta"] = value; }
        }

        private int TotalPreguntas
        {
            get { return (int)(ViewState["Total"] ?? 0); }
            set { ViewState["Total"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Comenzar();
            }
        }

        private void Comenzar()
        {
            int idUsuario = UsuarioActual.IdUsuario;
            int idIntento = 0;

            if (!Intentar(() => idIntento = ExamenLogica.IniciarOContinuar(idUsuario), lblResultado, null))
            {
                pnlExamen.Visible = false;
                return;
            }

            IdIntento = idIntento;
            Orden = 1;
            MostrarPregunta();
        }

        private void MostrarPregunta()
        {
            int idUsuario = UsuarioActual.IdUsuario;
            int idIntento = IdIntento;
            int orden = Orden;
            PreguntaIntento pregunta = null;
            int sinResponder = 0;

            bool correcto = Intentar(() =>
            {
                pregunta = ExamenLogica.ObtenerPregunta(idIntento, idUsuario, orden);
                if (pregunta.Orden == pregunta.TotalPreguntas)
                {
                    sinResponder = ExamenLogica.ContarSinResponder(idIntento, idUsuario);
                }
            }, lblResultado, null);

            if (!correcto)
            {
                pnlExamen.Visible = false;
                return;
            }

            IdPreguntaActual = pregunta.IdPregunta;
            TotalPreguntas = pregunta.TotalPreguntas;

            lblProgreso.Text = "Pregunta " + pregunta.Orden + " de " + pregunta.TotalPreguntas;
            lblEnunciado.Text = Server.HtmlEncode(pregunta.Enunciado);

            // Las opciones se generan segun lo que traiga la pregunta: el codigo
            // no asume cuantas son. (El texto se codifica porque RadioButtonList no lo hace.)
            rblOpciones.Items.Clear();
            foreach (Respuesta opcion in pregunta.Opciones)
            {
                rblOpciones.Items.Add(new ListItem(Server.HtmlEncode(opcion.Texto), opcion.IdRespuesta.ToString()));
            }

            rblOpciones.ClearSelection();
            if (pregunta.IdRespuestaElegida.HasValue)
            {
                ListItem elegida = rblOpciones.Items.FindByValue(pregunta.IdRespuestaElegida.Value.ToString());
                if (elegida != null)
                {
                    elegida.Selected = true;
                }
            }

            bool esUltima = pregunta.Orden >= pregunta.TotalPreguntas;
            btnAnterior.Enabled = pregunta.Orden > 1;
            btnSiguiente.Visible = !esUltima;

            lblAviso.Visible = esUltima && sinResponder > 0;
            if (lblAviso.Visible)
            {
                lblAviso.Text = sinResponder == 1
                    ? "Le queda 1 pregunta sin responder. Las preguntas sin responder cuentan como incorrectas."
                    : "Le quedan " + sinResponder + " preguntas sin responder. Las preguntas sin responder cuentan como incorrectas.";
            }
        }

        // Guarda lo que el estudiante marco en la pregunta actual (si marco algo).
        private bool GuardarSeleccion()
        {
            int idRespuesta;
            if (!int.TryParse(rblOpciones.SelectedValue, out idRespuesta))
            {
                return true;
            }

            int idIntento = IdIntento;
            int idUsuario = UsuarioActual.IdUsuario;
            int idPregunta = IdPreguntaActual;

            return Intentar(() => ExamenLogica.GuardarRespuesta(idIntento, idUsuario, idPregunta, idRespuesta), lblResultado, null);
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            if (!GuardarSeleccion())
            {
                return;
            }
            Orden = Math.Max(1, Orden - 1);
            MostrarPregunta();
        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (!GuardarSeleccion())
            {
                return;
            }
            Orden = Math.Min(TotalPreguntas, Orden + 1);
            MostrarPregunta();
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (!GuardarSeleccion())
            {
                return;
            }

            int idIntento = IdIntento;
            int idUsuario = UsuarioActual.IdUsuario;
            int idFinalizado = 0;

            if (Intentar(() => idFinalizado = ExamenLogica.Finalizar(idIntento, idUsuario), lblResultado, null))
            {
                Response.Redirect("~/Presentacion/Resultado.aspx?id=" + idFinalizado);
            }
        }
    }
}
