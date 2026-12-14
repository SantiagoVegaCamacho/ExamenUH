using System;
using Banco.Presentacion;

namespace Banco
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string destino = SesionHelper.EstaAutenticado
                ? "~/Presentacion/Inicio.aspx"
                : "~/Presentacion/Login.aspx";
            Response.Redirect(destino);
        }
    }
}
