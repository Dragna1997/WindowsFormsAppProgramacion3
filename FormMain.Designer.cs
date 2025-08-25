namespace WindowsFormsAppProgramacion3
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.btnStock = new System.Windows.Forms.Button();
            this.buttonInforme = new System.Windows.Forms.Button();
            this.buttonVentasDiarias = new System.Windows.Forms.Button();
            this.buttonVenta = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.buttonClientes = new System.Windows.Forms.Button();
            this.btnFacturacion = new System.Windows.Forms.Button();
            this.btnRealizarCompra = new System.Windows.Forms.Button();
            this.PBClose = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PBClose)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStock
            // 
            this.btnStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnStock.Location = new System.Drawing.Point(316, 13);
            this.btnStock.Name = "btnStock";
            this.btnStock.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnStock.Size = new System.Drawing.Size(195, 42);
            this.btnStock.TabIndex = 0;
            this.btnStock.Text = "Gestionar Stock";
            this.btnStock.UseVisualStyleBackColor = true;
            this.btnStock.Click += new System.EventHandler(this.btnGestionarStock);
            // 
            // buttonInforme
            // 
            this.buttonInforme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonInforme.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonInforme.Location = new System.Drawing.Point(316, 293);
            this.buttonInforme.Name = "buttonInforme";
            this.buttonInforme.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonInforme.Size = new System.Drawing.Size(195, 42);
            this.buttonInforme.TabIndex = 2;
            this.buttonInforme.Text = "Generar Informe De Ventas";
            this.buttonInforme.UseVisualStyleBackColor = true;
            this.buttonInforme.Click += new System.EventHandler(this.btnInformeDeVenta);
            // 
            // buttonVentasDiarias
            // 
            this.buttonVentasDiarias.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonVentasDiarias.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonVentasDiarias.Location = new System.Drawing.Point(316, 181);
            this.buttonVentasDiarias.Name = "buttonVentasDiarias";
            this.buttonVentasDiarias.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonVentasDiarias.Size = new System.Drawing.Size(195, 42);
            this.buttonVentasDiarias.TabIndex = 3;
            this.buttonVentasDiarias.Text = "Ventas Diarias";
            this.buttonVentasDiarias.UseVisualStyleBackColor = true;
            this.buttonVentasDiarias.Click += new System.EventHandler(this.BtnCajaDiaria);
            // 
            // buttonVenta
            // 
            this.buttonVenta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonVenta.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonVenta.Location = new System.Drawing.Point(132, 61);
            this.buttonVenta.Name = "buttonVenta";
            this.buttonVenta.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonVenta.Size = new System.Drawing.Size(195, 42);
            this.buttonVenta.TabIndex = 4;
            this.buttonVenta.Text = "Realizar Venta";
            this.buttonVenta.UseVisualStyleBackColor = true;
            this.buttonVenta.Click += new System.EventHandler(this.BtnRealizarVenta);
            // 
            // button6
            // 
            this.button6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button6.Location = new System.Drawing.Point(316, 237);
            this.button6.Name = "button6";
            this.button6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button6.Size = new System.Drawing.Size(195, 42);
            this.button6.TabIndex = 5;
            this.button6.Text = "Gestionar Proveedores";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.btnGestionarProveedores);
            // 
            // buttonClientes
            // 
            this.buttonClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClientes.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonClientes.Location = new System.Drawing.Point(316, 125);
            this.buttonClientes.Name = "buttonClientes";
            this.buttonClientes.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonClientes.Size = new System.Drawing.Size(195, 42);
            this.buttonClientes.TabIndex = 6;
            this.buttonClientes.Text = "Gestionar Clientes";
            this.buttonClientes.UseVisualStyleBackColor = true;
            this.buttonClientes.Click += new System.EventHandler(this.btnGestionarClientes);
            // 
            // btnFacturacion
            // 
            this.btnFacturacion.Location = new System.Drawing.Point(316, 349);
            this.btnFacturacion.Name = "btnFacturacion";
            this.btnFacturacion.Size = new System.Drawing.Size(195, 42);
            this.btnFacturacion.TabIndex = 8;
            this.btnFacturacion.Text = "Facturacion";
            this.btnFacturacion.UseVisualStyleBackColor = true;
            this.btnFacturacion.Click += new System.EventHandler(this.btnFacturacion_Click);
            // 
            // btnRealizarCompra
            // 
            this.btnRealizarCompra.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnRealizarCompra.Location = new System.Drawing.Point(501, 61);
            this.btnRealizarCompra.Name = "btnRealizarCompra";
            this.btnRealizarCompra.Size = new System.Drawing.Size(160, 39);
            this.btnRealizarCompra.TabIndex = 9;
            this.btnRealizarCompra.Text = "Compra";
            this.btnRealizarCompra.UseVisualStyleBackColor = true;
            this.btnRealizarCompra.Click += new System.EventHandler(this.btnRealizarCompra_Click);
            // 
            // PBClose
            // 
            this.PBClose.Image = ((System.Drawing.Image)(resources.GetObject("PBClose.Image")));
            this.PBClose.Location = new System.Drawing.Point(688, 338);
            this.PBClose.Name = "PBClose";
            this.PBClose.Size = new System.Drawing.Size(100, 100);
            this.PBClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBClose.TabIndex = 7;
            this.PBClose.TabStop = false;
            this.PBClose.Click += new System.EventHandler(this.PBClose_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 453);
            this.Controls.Add(this.btnRealizarCompra);
            this.Controls.Add(this.btnFacturacion);
            this.Controls.Add(this.PBClose);
            this.Controls.Add(this.btnStock);
            this.Controls.Add(this.buttonClientes);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.buttonVenta);
            this.Controls.Add(this.buttonVentasDiarias);
            this.Controls.Add(this.buttonInforme);
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PBClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button buttonInforme;
        private System.Windows.Forms.Button buttonVentasDiarias;
        private System.Windows.Forms.Button buttonVenta;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button buttonClientes;
        private System.Windows.Forms.PictureBox PBClose;
        private System.Windows.Forms.Button btnFacturacion;
        private System.Windows.Forms.Button btnRealizarCompra;
    }
}

