using System;
using Banco.Entidades;
using Banco.Logica;

namespace Banco.Presentacion
{
    public partial class Historial : PaginaBase
    {
        private const int ColumnaPersona = 0;
        private const int ColumnaCorreo = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            UsuarioSesion usuario = UsuarioActual;
            bool esAdmin = usuario.EsAdministrador;

            lblTitulo.Text = esAdmin ? "Todos los intentos" : "Mis intentos";
            Title = esAdmin ? "Todos los intentos" : "Mis intentos";

            // Persona y correo solo tienen sentido cuando se ven intentos de varias personas.
            gvHistorial.Columns[ColumnaPersona].Visible = esAdmin;
            gvHistorial.Columns[ColumnaCorreo].Visible = esAdmin;

            Intentar(() =>
            {
                gvHistorial.DataSource = ExamenLogica.ListarHistorial(usuario);
                gvHistorial.DataBind();
            }, lblResultado, null);
        }

        protected string TextoEstado(object elemento)
        {
            return EstaFinalizado(elemento) ? "Finalizado" : "En curso";
        }

        protected string TextoAciertos(object elemento)
        {
            Intento intento = (Intento)elemento;
            return intento.Aciertos.HasValue && intento.TotalPreguntas.HasValue
                ? intento.Aciertos.Value + " de " + intento.TotalPreguntas.Value
                : "—";
        }

        protected string TextoNota(object elemento)
        {
            Intento intento = (Intento)elemento;
            if (!intento.Nota.HasValue)
            {
                return "—";
            }
            string aprobo = ExamenLogica.Aprobo(intento.Nota.Value) ? "aprobado" : "reprobado";
            return intento.Nota.Value.ToString("0.##") + " (" + aprobo + ")";
        }

        protected bool EstaFinalizado(object elemento)
        {
            return ((Intento)elemento).Estado == "Finalizado";
        }

        protected bool PuedeContinuar(object elemento)
        {
            return ExamenLogica.PuedeContinuar((Intento)elemento, UsuarioActual);
        }
    }
}
