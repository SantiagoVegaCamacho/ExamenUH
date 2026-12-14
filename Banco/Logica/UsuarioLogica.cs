using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    public static class UsuarioLogica
    {
        private const int LargoMaximoCorreo = 150;
        private const int LargoMinimoClave = 8;
        private const int LargoMaximoClave = 100;

        private static readonly byte[] SalFalsa = new byte[16];
        private static readonly byte[] HashFalso = new byte[32];

        
        // Inicio de sesion
       
        public static UsuarioSesion Autenticar(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(clave))
            {
                return null;
            }

            Usuario usuario = UsuarioDatos.ObtenerPorCorreo(correo.Trim());

            if (usuario == null || !usuario.Activo)
            {
                // Se hace el mismo trabajo de hash para que el tiempo de respuesta
                // no revele si el correo existe.
                ClaveSegura.Verificar(clave, SalFalsa, HashFalso);
                return null;
            }

            if (!ClaveSegura.Verificar(clave, usuario.Sal, usuario.ClaveHash))
            {
                return null;
            }

            return new UsuarioSesion
            {
                IdUsuario = usuario.IdUsuario,
                Correo = usuario.Correo,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol
            };
        }

        
        // CRUD
        
        public static List<Usuario> Listar()
        {
            return UsuarioDatos.Listar();
        }

        public static Usuario Obtener(int idUsuario)
        {
            return UsuarioDatos.Obtener(idUsuario);
        }

        // Personas que todavia no tienen usuario. Al editar, se incluye la persona
        // del propio usuario en edicion (idUsuarioEnEdicion = 0 al crear).
        public static List<Persona> ListarPersonasDisponibles(int idUsuarioEnEdicion)
        {
            HashSet<int> ocupadas = new HashSet<int>(
                UsuarioDatos.Listar()
                    .Where(u => u.IdUsuario != idUsuarioEnEdicion)
                    .Select(u => u.IdPersona));

            return PersonaDatos.Listar().Where(p => !ocupadas.Contains(p.IdPersona)).ToList();
        }

        // clave: obligatoria al crear; al editar, vacia = no cambiar.
        // idUsuarioActual: quien esta haciendo el cambio (para evitar que se bloquee a si mismo).
        public static void Guardar(Usuario usuario, string clave, int idUsuarioActual)
        {
            ValidarDatos(usuario);

            bool esNuevo = usuario.IdUsuario == 0;
            bool hayClave = !string.IsNullOrEmpty(clave);

            if (esNuevo && !hayClave)
            {
                throw new ValidacionException("La contraseña es obligatoria.");
            }
            if (hayClave)
            {
                ValidarClave(clave);
                usuario.Sal = ClaveSegura.GenerarSal();
                usuario.ClaveHash = ClaveSegura.CalcularHash(clave, usuario.Sal);
            }

            Rol rol = RolDatos.Obtener(usuario.IdRol);
            if (rol == null)
            {
                throw new ValidacionException("El rol seleccionado no existe.");
            }

            if (esNuevo)
            {
                UsuarioDatos.Insertar(usuario);
                return;
            }

            Usuario actual = UsuarioDatos.Obtener(usuario.IdUsuario);
            if (actual == null)
            {
                throw new ValidacionException("El usuario no existe.");
            }

            if (actual.IdUsuario == idUsuarioActual
                && (actual.IdRol != usuario.IdRol || actual.Activo != usuario.Activo))
            {
                throw new ValidacionException("No puede cambiar su propio rol ni desactivar su propio usuario.");
            }

            bool seguiraSiendoAdminActivo = usuario.Activo && EsAdministrador(rol.Nombre);
            if (actual.Activo && EsAdministrador(actual.Rol) && !seguiraSiendoAdminActivo)
            {
                ExigirOtroAdministradorActivo(actual.IdUsuario);
            }

            UsuarioDatos.Actualizar(usuario);
        }

        // Si el usuario tiene intentos de examen, el procedimiento almacenado rechaza
        // el borrado y sugiere desactivarlo (se conserva el historial).
        public static void Eliminar(int idUsuario, int idUsuarioActual)
        {
            Usuario actual = UsuarioDatos.Obtener(idUsuario);
            if (actual == null)
            {
                throw new ValidacionException("El usuario no existe.");
            }
            if (actual.IdUsuario == idUsuarioActual)
            {
                throw new ValidacionException("No puede eliminar su propio usuario.");
            }
            if (actual.Activo && EsAdministrador(actual.Rol))
            {
                ExigirOtroAdministradorActivo(actual.IdUsuario);
            }

            UsuarioDatos.Eliminar(idUsuario);
        }

       
        // Reglas privadas
        
        private static void ValidarDatos(Usuario usuario)
        {
            string correo = (usuario.Correo ?? string.Empty).Trim();

            if (correo.Length == 0)
            {
                throw new ValidacionException("El correo es obligatorio.");
            }
            if (correo.Length > LargoMaximoCorreo)
            {
                throw new ValidacionException("El correo no puede superar " + LargoMaximoCorreo + " caracteres.");
            }
            if (!CorreoValido(correo))
            {
                throw new ValidacionException("El correo no tiene un formato válido.");
            }
            if (usuario.IdPersona <= 0)
            {
                throw new ValidacionException("Debe seleccionar una persona.");
            }
            if (usuario.IdRol <= 0)
            {
                throw new ValidacionException("Debe seleccionar un rol.");
            }

            usuario.Correo = correo;
        }

        private static void ValidarClave(string clave)
        {
            if (clave.Length < LargoMinimoClave)
            {
                throw new ValidacionException("La contraseña debe tener al menos " + LargoMinimoClave + " caracteres.");
            }
            if (clave.Length > LargoMaximoClave)
            {
                throw new ValidacionException("La contraseña no puede superar " + LargoMaximoClave + " caracteres.");
            }
        }

        private static bool CorreoValido(string correo)
        {
            try
            {
                return new MailAddress(correo).Address == correo;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool EsAdministrador(string nombreRol)
        {
            return string.Equals(nombreRol, NombresRol.Administrador, StringComparison.OrdinalIgnoreCase);
        }

        // Garantiza que el sistema nunca se quede sin un administrador activo.
        private static void ExigirOtroAdministradorActivo(int idUsuarioExcluido)
        {
            bool hayOtro = UsuarioDatos.Listar()
                .Any(u => u.IdUsuario != idUsuarioExcluido && u.Activo && EsAdministrador(u.Rol));

            if (!hayOtro)
            {
                throw new ValidacionException("Debe quedar al menos un administrador activo.");
            }
        }
    }
}
