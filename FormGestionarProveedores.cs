using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppProgramacion3
{
    public partial class FormGestionarProveedores : Form
    {
        public FormGestionarProveedores()
        {
            InitializeComponent();
            CargarCategorias();
            CargarProveedores();
        }

        private void CargarCategorias()
        {
            using var conn = new FerreteriaBD().GetConnection();
            conn.Open();
            var cmd = new MySqlCommand("SELECT id_categoria, nombre_categoria FROM categoria", conn);
            var adapter = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            cmbCategoria.DataSource = dt;
            cmbCategoria.ValueMember = "id_categoria";
            cmbCategoria.DisplayMember = "nombre_categoria";
        }

        private void CargarProveedores()
        {
            using var conn = new FerreteriaBD().GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                SELECT p.id_proveedor, p.nombre_proveedor, p.telefono, p.correo, p.direccion, c.nombre_categoria
                FROM proveedor p
                JOIN categoria c ON p.id_categoria = c.id_categoria", conn);
            var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            dgvProveedores.DataSource = table;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FormMain frm = new FormMain();
            frm.Show();
            this.Close();
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
