using System.Web;
using Banco.Entidades;

namespace Banco.Presentacion
{
    public static class SesionHelper
    {
        private const string ClaveUsuario = "UsuarioActual";
        private const string ClaveMensaje = "MensajePendiente";

        public static UsuarioSesion Usuario
        {
            get { return HttpContext.Current.Session[ClaveUsuario] as UsuarioSesion; }
        }

        public static bool EstaAutenticado
        {
            get { return Usuario != null; }
        }

        public static void Iniciar(UsuarioSesion usuario)
        {
            HttpContext.Current.Session[ClaveUsuario] = usuario;
        }

        public static void Cerrar()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }

        public static void PonerMensaje(string mensaje)
        {
            HttpContext.Current.Session[ClaveMensaje] = mensaje;
        }

        public static string TomarMensaje()
        {
            string mensaje = HttpContext.Current.Session[ClaveMensaje] as string;
            HttpContext.Current.Session.Remove(ClaveMensaje);
            return mensaje;
        }
    }
}
