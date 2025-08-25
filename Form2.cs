using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace WindowsFormsAppProgramacion3
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (usuario == "" || contrasena == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection("server=localhost;database=ferreteria_industrial;uid=root;pwd=root;"))
                {
                    conn.Open();
                    string query = "SELECT id_usuario, rol FROM usuario WHERE nombre_usuario=@usuario AND contrasena=@contrasena";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@contrasena", contrasena);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Sesion.IdUsuario = reader.GetInt32("id_usuario");
                                Sesion.NombreUsuario = usuario;
                                Sesion.Rol = reader.GetString("rol");

                                FormMain main = new FormMain();
                                this.Hide();
                                main.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Usuario o contraseña incorrectos.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la conexión: " + ex.Message);
            }
        }
    }
}
