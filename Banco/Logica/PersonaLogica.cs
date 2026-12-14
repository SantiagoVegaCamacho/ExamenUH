using System.Collections.Generic;
using Banco.Datos;
using Banco.Entidades;

namespace Banco.Logica
{
    public static class PersonaLogica
    {
        private const int LargoMaximoNombre = 80;
        private const int LargoMaximoApellidos = 120;

        public static List<Persona> Listar()
        {
            return PersonaDatos.Listar();
        }

        public static Persona Obtener(int idPersona)
        {
            return PersonaDatos.Obtener(idPersona);
        }

        public static void Guardar(Persona persona)
        {
            Validar(persona);

            if (persona.IdPersona == 0)
            {
                PersonaDatos.Insertar(persona);
                return;
            }

            ExigirExistente(persona.IdPersona);
            PersonaDatos.Actualizar(persona);
        }

        // Si la persona tiene un usuario asociado, el procedimiento almacenado
        // rechaza el borrado: no se eliminan datos en uso.
        public static void Eliminar(int idPersona)
        {
            ExigirExistente(idPersona);
            PersonaDatos.Eliminar(idPersona);
        }

        private static void Validar(Persona persona)
        {
            string nombre = (persona.Nombre ?? string.Empty).Trim();
            string apellidos = (persona.Apellidos ?? string.Empty).Trim();

            if (nombre.Length == 0)
            {
                throw new ValidacionException("El nombre es obligatorio.");
            }
            if (apellidos.Length == 0)
            {
                throw new ValidacionException("Los apellidos son obligatorios.");
            }
            if (nombre.Length > LargoMaximoNombre)
            {
                throw new ValidacionException("El nombre no puede superar " + LargoMaximoNombre + " caracteres.");
            }
            if (apellidos.Length > LargoMaximoApellidos)
            {
                throw new ValidacionException("Los apellidos no pueden superar " + LargoMaximoApellidos + " caracteres.");
            }
            if (persona.IdTipo <= 0)
            {
                throw new ValidacionException("Debe seleccionar un tipo de persona.");
            }

            persona.Nombre = nombre;
            persona.Apellidos = apellidos;
        }

        private static void ExigirExistente(int idPersona)
        {
            if (PersonaDatos.Obtener(idPersona) == null)
            {
                throw new ValidacionException("La persona no existe.");
            }
        }
    }
}
