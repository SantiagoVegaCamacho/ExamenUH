using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.Datos
{
    internal static class Db
    {
        private static string Cadena
        {
            get
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["ExamenDB"];
                if (cs == null)
                {
                    throw new DatosException("Falta la cadena de conexión ExamenDB en Web.config.", null);
                }
                return cs.ConnectionString;
            }
        }

        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        public static SqlParameter PBin(string nombre, byte[] valor, int tamano)
        {
            return new SqlParameter(nombre, SqlDbType.VarBinary, tamano)
            {
                Value = valor == null ? (object)DBNull.Value : valor
            };
        }

        public static SqlParameter PDec(string nombre, decimal valor, byte precision, byte escala)
        {
            return new SqlParameter(nombre, SqlDbType.Decimal)
            {
                Precision = precision,
                Scale = escala,
                Value = valor
            };
        }

        private static T Correr<T>(string procedimiento, SqlParameter[] parametros, Func<SqlCommand, T> accion)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(Cadena))
                using (SqlCommand cmd = new SqlCommand(procedimiento, cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }
                    cn.Open();
                    return accion(cmd);
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        private static Exception Traducir(SqlException ex)
        {
            if (ex.Number >= 50000)
            {
                return new ValidacionException(ex.Message);
            }
            if (ex.Number == 2601 || ex.Number == 2627)
            {
                return new ValidacionException("Ya existe un registro con esos datos.");
            }
            if (ex.Number == 547)
            {
                return new ValidacionException("La operación no es válida porque el registro está relacionado con otros datos.");
            }
            return new DatosException("No se pudo completar la operación con la base de datos.", ex);
        }

        public static List<T> Listar<T>(string procedimiento, Func<SqlDataReader, T> mapa, params SqlParameter[] parametros)
        {
            return Correr<List<T>>(procedimiento, parametros, cmd =>
            {
                List<T> lista = new List<T>();
                using (SqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(mapa(lector));
                    }
                }
                return lista;
            });
        }

        public static T Uno<T>(string procedimiento, Func<SqlDataReader, T> mapa, params SqlParameter[] parametros) where T : class
        {
            List<T> lista = Listar<T>(procedimiento, mapa, parametros);
            return lista.Count > 0 ? lista[0] : null;
        }

        public static void Ejecutar(string procedimiento, params SqlParameter[] parametros)
        {
            Correr<int>(procedimiento, parametros, cmd => cmd.ExecuteNonQuery());
        }

        public static T Escalar<T>(string procedimiento, params SqlParameter[] parametros)
        {
            return Correr<T>(procedimiento, parametros, cmd =>
            {
                object valor = cmd.ExecuteScalar();
                return (T)Convert.ChangeType(valor, typeof(T));
            });
        }

        public static void Leer(string procedimiento, Action<SqlDataReader> procesar, params SqlParameter[] parametros)
        {
            Correr<int>(procedimiento, parametros, cmd =>
            {
                using (SqlDataReader lector = cmd.ExecuteReader())
                {
                    procesar(lector);
                }
                return 0;
            });
        }
    }
}
