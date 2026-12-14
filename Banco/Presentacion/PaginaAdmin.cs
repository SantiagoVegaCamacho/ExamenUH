using Banco.Entidades;

namespace Banco.Presentacion
{
    public class PaginaAdmin : PaginaBase
    {
        protected override string RolRequerido
        {
            get { return NombresRol.Administrador; }
        }
    }
}
