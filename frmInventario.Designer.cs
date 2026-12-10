using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlInventarioApp
{
    partial class frmInventario
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitulo;

        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblProducto;
        private TextBox txtProducto;

        private Label lblCosto;
        private TextBox txtCosto;
        private Label lblExistencia;
        private TextBox txtExistencia;
        private Label lblMinimo;
        private TextBox txtMinimo;

        private Label lblMovimiento;
        private TextBox txtMovimiento;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;

        private Label lblResumen;

        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;

        private ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInventario));
            lblTitulo = new Label();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblProducto = new Label();
            txtProducto = new TextBox();
            lblCosto = new Label();
            txtCosto = new TextBox();
            lblExistencia = new Label();
            txtExistencia = new TextBox();
            lblMinimo = new Label();
            txtMinimo = new TextBox();
            lblMovimiento = new Label();
            txtMovimiento = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            lblResumen = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(255, 128, 255);
            lblTitulo.Location = new Point(64, 69);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(369, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Almacén La Económica - Inventario (frmInventario)";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.BackColor = Color.White;
            lblCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.ForeColor = Color.FromArgb(255, 128, 255);
            lblCodigo.Location = new Point(64, 111);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(48, 15);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.FromArgb(255, 192, 255);
            txtCodigo.Location = new Point(150, 108);
            txtCodigo.MaxLength = 3;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 23);
            txtCodigo.TabIndex = 0;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProducto.ForeColor = Color.FromArgb(255, 128, 255);
            lblProducto.Location = new Point(297, 111);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(61, 15);
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Producto:";
            // 
            // txtProducto
            // 
            txtProducto.BackColor = Color.FromArgb(255, 192, 255);
            txtProducto.Location = new Point(367, 108);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(275, 23);
            txtProducto.TabIndex = 1;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.BackColor = Color.White;
            lblCosto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCosto.ForeColor = Color.FromArgb(255, 128, 255);
            lblCosto.Location = new Point(64, 153);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(41, 15);
            lblCosto.TabIndex = 3;
            lblCosto.Text = "Costo:";
            // 
            // txtCosto
            // 
            txtCosto.BackColor = Color.FromArgb(255, 192, 255);
            txtCosto.Location = new Point(150, 150);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(125, 23);
            txtCosto.TabIndex = 2;
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExistencia.ForeColor = Color.FromArgb(255, 128, 255);
            lblExistencia.Location = new Point(297, 153);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(65, 15);
            lblExistencia.TabIndex = 4;
            lblExistencia.Text = "Existencia:";
            // 
            // txtExistencia
            // 
            txtExistencia.BackColor = Color.FromArgb(255, 192, 255);
            txtExistencia.Location = new Point(367, 150);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(120, 23);
            txtExistencia.TabIndex = 3;
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMinimo.ForeColor = Color.FromArgb(255, 128, 255);
            lblMinimo.Location = new Point(517, 153);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(52, 15);
            lblMinimo.TabIndex = 5;
            lblMinimo.Text = "Mínimo:";
            // 
            // txtMinimo
            // 
            txtMinimo.BackColor = Color.FromArgb(255, 192, 255);
            txtMinimo.Location = new Point(577, 150);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(110, 23);
            txtMinimo.TabIndex = 4;
            // 
            // lblMovimiento
            // 
            lblMovimiento.AutoSize = true;
            lblMovimiento.BackColor = Color.White;
            lblMovimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMovimiento.ForeColor = Color.FromArgb(255, 128, 255);
            lblMovimiento.Location = new Point(64, 196);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(78, 15);
            lblMovimiento.TabIndex = 6;
            lblMovimiento.Text = "Movimiento:";
            // 
            // txtMovimiento
            // 
            txtMovimiento.BackColor = Color.FromArgb(255, 192, 255);
            txtMovimiento.Location = new Point(148, 193);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(125, 23);
            txtMovimiento.TabIndex = 5;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Checked = true;
            rbtEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rbtEntrada.ForeColor = Color.FromArgb(255, 128, 255);
            rbtEntrada.Location = new Point(297, 195);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(67, 19);
            rbtEntrada.TabIndex = 6;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            rbtEntrada.UseVisualStyleBackColor = true;
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtSalida.ForeColor = Color.FromArgb(255, 128, 255);
            rbtSalida.Location = new Point(374, 195);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(57, 19);
            rbtSalida.TabIndex = 7;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResumen.ForeColor = Color.FromArgb(255, 128, 255);
            lblResumen.Location = new Point(64, 230);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(321, 17);
            lblResumen.TabIndex = 8;
            lblResumen.Text = "Existencia actual: 0 | Valor del Inventario: RD$ 0.00";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(255, 128, 255);
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.Black;
            btnRegistrar.Location = new Point(160, 309);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(115, 32);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.BackColor = Color.FromArgb(255, 128, 255);
            btnAplicar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAplicar.ForeColor = Color.Black;
            btnAplicar.Location = new Point(288, 309);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(115, 32);
            btnAplicar.TabIndex = 9;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = false;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(255, 128, 255);
            btnNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.Black;
            btnNuevo.Location = new Point(416, 309);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(135, 32);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 128, 255);
            btnSalir.ForeColor = Color.Black;
            btnSalir.Location = new Point(577, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(115, 32);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(715, 362);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevo);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblResumen);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(txtMovimiento);
            Controls.Add(lblMovimiento);
            Controls.Add(txtMinimo);
            Controls.Add(lblMinimo);
            Controls.Add(txtExistencia);
            Controls.Add(lblExistencia);
            Controls.Add(txtCosto);
            Controls.Add(lblCosto);
            Controls.Add(txtProducto);
            Controls.Add(lblProducto);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmInventario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Almacén La Económica - Inventario (frmInventario)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
