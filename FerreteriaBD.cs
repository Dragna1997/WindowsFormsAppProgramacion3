using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace WindowsFormsAppProgramacion3
{
    internal class ConexionMySQL
    {
        // Atributos
        private static string cadena = "server=localhost;database=ferreteria_industrial;Uid=root;Pwd=root;";
        public static MySqlConnection conn = new MySqlConnection(cadena);

        // Métodos
        public static void AbrirConexion()
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    MessageBox.Show("Conexión OK");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        public static void CerrarConexion()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        // Ejecutar SELECT (con retorno de datos)
        public static DataTable List(string query)
        {
            try
            {
                DataTable memoria = new DataTable();
                AbrirConexion();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader lector = cmd.ExecuteReader();
                memoria.Load(lector);
                return memoria;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar consulta: " + ex.Message);
            }
            finally
            {
                CerrarConexion();
            }
        }

        // Ejecutar INSERT, UPDATE, DELETE (sin retorno de datos)
        public static void EjecutarSQL(string query, List<MySqlParameter> parametros)
        {
            try
            {
                AbrirConexion();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros.ToArray());
                    }

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar SQL: " + ex.Message);
            }
            finally
            {
                CerrarConexion();
            }
        }
    }
}
