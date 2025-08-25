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
    public partial class FormStock : Form
    {
        public FormStock()
        {
            InitializeComponent();
            CargarStock();
            dgvStock.CellDoubleClick += dgvStock_CellDoubleClick;
        }

        private void CargarStock()
        {
            try
            {
                string query = "SELECT id_producto, nombre, descripcion, codigo, precio, stock, id_categoria FROM producto";
                DataTable stock = ConexionMySQL.List(query);
                dgvStock.DataSource = stock;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el stock: {ex.Message}");
            }
        }

        private void LimpiarCampos()
        {
            txtProductoID.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtCodigo.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtCategoria.Clear();
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            FormMain frm = new FormMain();
            frm.Show();
            this.Close();
        }
        private void BtnAgregarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO producto 
                        (nombre, descripcion, codigo, precio, stock, id_categoria)
                         VALUES 
                        (@nombre, @descripcion, @codigo, @precio, @stock, @id_categoria)";

                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@nombre", txtNombre.Text.Trim()),
            new MySqlParameter("@descripcion", txtDescripcion.Text.Trim()),
            new MySqlParameter("@codigo", txtCodigo.Text.Trim()),
            new MySqlParameter("@precio", txtPrecio.Text.Trim()),
            new MySqlParameter("@stock", txtCantidad.Text.Trim()),
            new MySqlParameter("@id_categoria", txtCategoria.Text.Trim()),
        };

                ConexionMySQL.EjecutarSQL(query, parametros);

                MessageBox.Show("Cliente agregado correctamente.");
                CargarStock();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar cliente: {ex.Message}");
            }
        }

        private void BtnActualizarProducto_Click_1(object sender, EventArgs e)
        {
            try
            {
                string query = @"UPDATE producto SET 
                            nombre = @nombre,
                            descripcion = @descripcion,
                            codigo = @codigo,
                            id_categoria = @id_categoria,
                            precio = @precio,
                            stock = @stock
                        WHERE id_producto = @id_producto";

                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@id_producto", int.Parse(txtProductoID.Text)),
            new MySqlParameter("@nombre", txtNombre.Text.Trim()),
            new MySqlParameter("@descripcion", txtDescripcion.Text.Trim()),
            new MySqlParameter("@codigo", txtCodigo.Text.Trim()),
            new MySqlParameter("@id_categoria", txtCategoria.Text.Trim()),
            new MySqlParameter("@precio", txtPrecio.Text.Trim()),
            new MySqlParameter("@stock", txtCantidad.Text.Trim()),
        };

                ConexionMySQL.EjecutarSQL(query, parametros);

                MessageBox.Show("Cliente modificado correctamente.");
                CargarStock();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar cliente: {ex.Message}");
            }
        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM producto WHERE id_producto = @id_producto";

                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@id_producto", int.Parse(txtProductoID.Text))
        };

                ConexionMySQL.EjecutarSQL(query, parametros);

                MessageBox.Show("Cliente eliminado correctamente.");
                CargarStock();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar cliente: {ex.Message}");
            }
        }

        private void dgvStock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvStock.Rows[e.RowIndex];

                if (fila.Cells["id_producto"] != null)
                    txtProductoID.Text = fila.Cells["id_producto"].Value?.ToString();

                if (fila.Cells["nombre"] != null)
                    txtNombre.Text = fila.Cells["nombre"].Value?.ToString();

                if (fila.Cells["descripcion"] != null)
                    txtDescripcion.Text = fila.Cells["descripcion"].Value?.ToString();

                if (fila.Cells["codigo"] != null)
                    txtCodigo.Text = fila.Cells["codigo"].Value?.ToString();

                if (fila.Cells["id_categoria"] != null)
                    txtCategoria.Text = fila.Cells["id_categoria"].Value?.ToString();

                if (fila.Cells["precio"] != null)
                    txtPrecio.Text = fila.Cells["precio"].Value?.ToString();

                if (fila.Cells["stock"] != null)
                    txtCantidad.Text = fila.Cells["stock"].Value?.ToString();
            }
        }
        private void BuscarProductoPorID()
        {
            if (int.TryParse(txtProductoID.Text.Trim(), out int productoID))
            {
                string query = "SELECT * FROM producto WHERE id_producto = @id_producto";
                var parametros = new List<MySqlParameter>()
        {
            new MySqlParameter("@id_producto", productoID)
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
                                txtDescripcion.Text = reader["descripcion"].ToString();
                                txtCodigo.Text = reader["codigo"].ToString();
                                txtCategoria.Text = reader["id_categoria"].ToString();
                                txtPrecio.Text = reader["precio"].ToString();
                                txtCantidad.Text = reader["stock"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Producto no encontrado.");
                                LimpiarCampos();
                                txtProductoID.Focus();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar producto: " + ex.Message);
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

        private void txtProductoID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BuscarProductoPorID();
                e.SuppressKeyPress = true; // evita beep
            }
        }
    }
}
