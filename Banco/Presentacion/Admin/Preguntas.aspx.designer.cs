namespace Banco.Presentacion.Admin
{
    public partial class Preguntas
    {
        protected global::System.Web.UI.WebControls.Label lblResultado;
        protected global::System.Web.UI.WebControls.Label lblTitulo;
        protected global::System.Web.UI.WebControls.HiddenField hfIdPregunta;
        protected global::System.Web.UI.WebControls.Label lblEnunciado;
        protected global::System.Web.UI.WebControls.TextBox txtEnunciado;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEnunciado;
        protected global::System.Web.UI.WebControls.CheckBox chkActiva;
        protected global::System.Web.UI.WebControls.Button btnGuardar;
        protected global::System.Web.UI.WebControls.Button btnNueva;
        protected global::System.Web.UI.WebControls.Panel pnlRespuestas;
        protected global::System.Web.UI.WebControls.Label lblEstado;
        protected global::System.Web.UI.WebControls.Label lblResultadoRespuesta;
        protected global::System.Web.UI.WebControls.HiddenField hfIdRespuesta;
        protected global::System.Web.UI.WebControls.Label lblTexto;
        protected global::System.Web.UI.WebControls.TextBox txtTexto;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvTexto;
        protected global::System.Web.UI.WebControls.CheckBox chkCorrecta;
        protected global::System.Web.UI.WebControls.Button btnGuardarRespuesta;
        protected global::System.Web.UI.WebControls.Button btnCancelarRespuesta;
        protected global::System.Web.UI.WebControls.GridView gvRespuestas;
        protected global::System.Web.UI.WebControls.GridView gvPreguntas;
    }
}
