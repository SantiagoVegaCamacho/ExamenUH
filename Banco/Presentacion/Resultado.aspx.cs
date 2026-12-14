using System;
using System.Collections.Generic;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion
{
    public partial class Resultado : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            int idIntento;
            if (!int.TryParse(Request.QueryString["id"], out idIntento))
            {
                MostrarMensaje(lblResultado, "El resultado solicitado no es válido.", false);
                return;
            }

            // La BD solo entrega el resultado al dueño del intento o al administrador.
            ResultadoIntento resultado = null;
            UsuarioSesion usuario = UsuarioActual;
            if (!Intentar(() => resultado = ExamenLogica.ObtenerResultado(idIntento, usuario), lblResultado, null))
            {
                return;
            }
            if (resultado == null || resultado.Intento == null || !resultado.Intento.Nota.HasValue)
            {
                MostrarMensaje(lblResultado, "El resultado no existe.", false);
                return;
            }

            Intento intento = resultado.Intento;
            decimal nota = intento.Nota.Value;
            bool aprobo = ExamenLogica.Aprobo(nota);

            lblInfo.Text = Server.HtmlEncode(intento.Persona + " · " + intento.FechaFin.GetValueOrDefault().ToString("dd/MM/yyyy HH:mm"));
            lblNota.Text = nota.ToString("0.##");
            lblEstado.Text = aprobo
                ? "Aprobado"
                : "Reprobado";
            lblEstado.CssClass = aprobo ? "estado aprobado" : "estado reprobado";
            lblAciertos.Text = "Respuestas correctas: " + intento.Aciertos + " de " + intento.TotalPreguntas
                + " (nota mínima para aprobar: " + ExamenLogica.NotaMinimaAprobacion.ToString("0.##") + ").";

            List<DetalleResultado> falladas = ExamenLogica.ObtenerFalladas(resultado);
            gvFalladas.DataSource = falladas;
            gvFalladas.DataBind();

            pnlResultado.Visible = true;
        }
    }
}
