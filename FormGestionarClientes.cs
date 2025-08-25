using MySql.Data.MySqlClient;
using SistemaFacturacionDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppProgramacion3
{
    public partial class FormGestionarClientes : Form
    {
        public FormGestionarClientes()
        {
            InitializeComponent();
            CargarClientes();
            dgvCliente.CellDoubleClick += dgvCliente_CellDoubleClick;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FormMain frm = new FormMain();
            frm.Show();
            this.Close();
        }

        private void CargarClientes()
        {
            try
            {
                string query = "SELECT id_cliente, nombre, apellido, cuit, direccion, telefono, correo_electronico, id_localidad FROM cliente";
                DataTable clientes = ConexionMySQL.List(query);
                dgvCliente.DataSource = clientes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}");
            }
        }

        private void BtnAgregarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO cliente 
                        (nombre, apellido, cuit, direccion, telefono, correo_electronico, id_localidad)
                         VALUES 
                        (@nombre, @apellido, @cuit, @direccion, @telefono, @correo_electronico, @id_localidad)";

                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@nombre", txtNombre.Text.Trim()),
            new MySqlParameter("@apellido", txtApellido.Text.Trim()),
            new MySqlParameter("@cuit", txtDNI.Text.Trim()),
            new MySqlParameter("@direccion", txtDireccion.Text.Trim()),
            new MySqlParameter("@telefono", txtContacto.Text.Trim()),
            new MySqlParameter("@correo_electronico", txtEmail.Text.Trim()),
            new MySqlParameter("@id_localidad", txtLocalidad.Text.Trim())
        };

                ConexionMySQL.EjecutarSQL(query, parametros);

                MessageBox.Show("Cliente agregado correctamente.");
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar cliente: {ex.Message}");
            }
        }

        private void btnModificarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"UPDATE cliente SET 
                            nombre = @nombre,
                            apellido = @apellido,
                            cuit = @cuit,
                            direccion = @direccion,
                            telefono = @telefono,
                            correo_electronico = @correo_electronico,
                            id_localidad = @id_localidad
                        WHERE id_cliente = @id_cliente";

                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@id_cliente", int.Parse(txtClienteID.Text)),
            new MySqlParameter("@nombre", txtNombre.Text.Trim()),
            new MySqlParameter("@apellido", txtApellido.Text.Trim()),
            new MySqlParameter("@cuit", txtDNI.Text.Trim()),
            new MySqlParameter("@direccion", txtDireccion.Text.Trim()),
            new MySqlParameter("@telefono", txtContacto.Text.Trim()),
            new MySqlParameter("@correo_electronico", txtEmail.Text.Trim()),
            new MySqlParameter("@id_localidad", txtLocalidad.Text.Trim())
        };

                ConexionMySQL.EjecutarSQL(query, parametros);

                MessageBox.Show("Cliente modificado correctamente.");
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar cliente: {ex.Message}");
            }
        }

        private void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM cliente WHERE id_cliente = @id_cliente";

                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@id_cliente", int.Parse(txtClienteID.Text))
        };

                ConexionMySQL.EjecutarSQL(query, parametros);

                MessageBox.Show("Cliente eliminado correctamente.");
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar cliente: {ex.Message}");
            }
        }

        private void dgvCliente_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow filaSeleccionada = dgvCliente.Rows[e.RowIndex];

                if (dgvCliente.Columns.Contains("id_cliente"))
                    txtClienteID.Text = filaSeleccionada.Cells["id_cliente"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("nombre"))
                    txtNombre.Text = filaSeleccionada.Cells["nombre"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("apellido"))
                    txtApellido.Text = filaSeleccionada.Cells["apellido"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("cuit"))
                    txtDNI.Text = filaSeleccionada.Cells["cuit"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("direccion"))
                    txtDireccion.Text = filaSeleccionada.Cells["direccion"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("telefono"))
                    txtContacto.Text = filaSeleccionada.Cells["telefono"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("correo_electronico"))
                    txtEmail.Text = filaSeleccionada.Cells["correo_electronico"]?.Value?.ToString();

                if (dgvCliente.Columns.Contains("id_localidad"))
                    txtLocalidad.Text = filaSeleccionada.Cells["id_localidad"]?.Value.ToString();
            }
        }

        private void LimpiarCampos()
        {
            txtClienteID.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();
            txtDireccion.Clear();
            txtContacto.Clear();
            txtEmail.Clear();
            txtLocalidad.Clear();
        }

        private void BuscarClientePorID()
        {
            if (int.TryParse(txtClienteID.Text.Trim(), out int clienteID))
            {
                string query = "SELECT * FROM cliente WHERE id_cliente = @id_cliente";
                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@id_cliente", clienteID)
        };

                try
                {
                    ConexionMySQL.AbrirConexion();
                    using (MySqlCommand cmd = new MySqlCommand(query, ConexionMySQL.conn))
                    {
                        cmd.Parameters.AddRange(parametros.ToArray());
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtNombre.Text = reader["nombre"].ToString();
                                txtApellido.Text = reader["apellido"].ToString();
                                txtDNI.Text = reader["cuit"].ToString();
                                txtDireccion.Text = reader["direccion"].ToString();
                                txtContacto.Text = reader["telefono"].ToString();
                                txtEmail.Text = reader["correo_electronico"].ToString();
                                txtLocalidad.Text = reader["id_localidad"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Cliente no encontrado.");
                                LimpiarCampos();
                                txtClienteID.Focus();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar cliente: " + ex.Message);
                }
                finally
                {
                    ConexionMySQL.CerrarConexion();
                }
            }
            else
            {
                MessageBox.Show("ID inválido.");
            }
        }

        private void txtClienteID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BuscarClientePorID();
                e.SuppressKeyPress = true; // evita beep
            }
        }
    }
}
