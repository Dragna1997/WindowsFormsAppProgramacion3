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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        private void btnGestionarStock(object sender, EventArgs e)
        {
            FormStock formStock = new FormStock();
            formStock.Show();
            this.Hide();
        }

        private void btnGestionarClientes(object sender, EventArgs e)
        {
            FormGestionarClientes formGestionarClientes = new FormGestionarClientes();
            formGestionarClientes.Show();
            this.Hide();
        }


        private void btnGestionarProveedores(object sender, EventArgs e)
        {
            FormGestionarProveedores formGestionarProveedores = new FormGestionarProveedores();
            formGestionarProveedores.Show();
            this.Hide();
        }

        private void BtnRealizarVenta(object sender, EventArgs e)
        {
            FormGestionarVenta formGestionarVenta = new FormGestionarVenta();
            formGestionarVenta.Show();
            this.Hide();
        }

        private void BtnCajaDiaria(object sender, EventArgs e)
        {
            FormVentasDiarias formGestionar = new FormVentasDiarias();
            formGestionar.Show();
            this.Hide();
        }

        private void btnInformeDeVenta(object sender, EventArgs e)
        {
            FormInformesDeVenta formInformesDeVenta = new FormInformesDeVenta();
            formInformesDeVenta.Show();
            this.Hide();
        }

        private void btnFacturacion_Click(object sender, EventArgs e)
        {
            FormFacturacion formFacturacion = new FormFacturacion();
            formFacturacion.Show();
            this.Hide();
        }

        private void PBClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRealizarCompra_Click(object sender, EventArgs e)
        {
            FormGestionarCompra formGestionarCompra = new FormGestionarCompra();
            formGestionarCompra.Show();
            this.Hide();
        }
    }
}
