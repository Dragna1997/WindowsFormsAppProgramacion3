using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaFacturacionDB
{
    public class ConexionSistemaFacturacionDB
    {
        //propiedad son variables de la clase
        public static SqlConnection con;

        //metodos son funcionalidades de las clases (acciones)
        public static void Open()
        {
            try
            {
                string proveedor = "data source =.\\SQLEXPRESS; initial catalog=SistemaFacturacionDB; integrated security=True";
                con = new SqlConnection(proveedor);
                con.Open();
                //MessageBox.Show("Conectado");
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        public static void Close()
        {
            con.Close();
        }
        public static DataTable List(string query)
        {
            try
            {
                DataTable memoria = new DataTable();
                Open();//metodo interno
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader lector;

                lector = cmd.ExecuteReader();//ejecutar lectura
                memoria.Load(lector);
                return memoria;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                con.Close();//metodo interno
            }

        }
        public static void EjecutarSQL(string query)
        {
            try
            {
                Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = query;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                con.Close();
            }
        }
    }
}