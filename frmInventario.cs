using System;
using System.Globalization;
using System.Windows.Forms;

namespace ControlInventarioApp
{
    public partial class frmInventario : Form
    {
        private bool productoRegistrado = false;
        private string codigoActual = "";
        private string nombreProducto = "";
        private decimal costoUnitario = 0m;
        private int existenciaActual = 0;
        private int stockMinimo = 0;

        private readonly CultureInfo culturaRD = new CultureInfo("es-DO");

        public frmInventario()
        {
            InitializeComponent();
            ConfigurarEstadoInicial();
        }

        private void ConfigurarEstadoInicial()
        {
            productoRegistrado = false;
            BloquearCamposRegistro(false);
            HabilitarControlesMovimiento(false);
            rbtEntrada.Checked = true;
            lblResumen.Text = "Existencia actual: 0 | Valor del Inventario: RD$ 0.00";
        }

        private void BloquearCamposRegistro(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
            btnRegistrar.Enabled = !bloquear;
        }

        private void HabilitarControlesMovimiento(bool habilitar)
        {
            txtMovimiento.Enabled = habilitar;
            rbtEntrada.Enabled = habilitar;
            rbtSalida.Enabled = habilitar;
            btnAplicar.Enabled = habilitar;
        }

        private void ActualizarResumenVisual()
        {
            decimal valorInventario = existenciaActual * costoUnitario;
            lblResumen.Text = $"Existencia actual: {existenciaActual} | Valor del Inventario: RD$ {valorInventario.ToString("N2", culturaRD)}";
        }

        private bool ValidarCamposRegistro()
        {
            errorProvider1.Clear();
            bool valido = true;

            string cod = txtCodigo.Text.Trim();
            if (cod.Length != 3 || !int.TryParse(cod, out _))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 3 dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider1.SetError(txtProducto, "El nombre del producto no puede estar vacío.");
                valido = false;
            }

            bool costoOk = decimal.TryParse(txtCosto.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal costo) ||
                           decimal.TryParse(txtCosto.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out costo);
            if (!costoOk || costo <= 0)
            {
                errorProvider1.SetError(txtCosto, "Ingrese un costo decimal mayor que 0.");
                valido = false;
            }

            if (!int.TryParse(txtExistencia.Text.Trim(), out int existencia) || existencia < 0)
            {
                errorProvider1.SetError(txtExistencia, "Ingrese una existencia entera de 0 en adelante.");
                valido = false;
            }

            if (!int.TryParse(txtMinimo.Text.Trim(), out int minimo) || minimo <= 0)
            {
                errorProvider1.SetError(txtMinimo, "Ingrese un mínimo entero mayor que 0.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los indicadores de error.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return valido;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposRegistro())
                return;

            codigoActual = txtCodigo.Text.Trim();
            nombreProducto = txtProducto.Text.Trim();
            costoUnitario = decimal.TryParse(txtCosto.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal c)
                ? c
                : decimal.Parse(txtCosto.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture);
            existenciaActual = int.Parse(txtExistencia.Text.Trim());
            stockMinimo = int.Parse(txtMinimo.Text.Trim());

            productoRegistrado = true;
            BloquearCamposRegistro(true);
            HabilitarControlesMovimiento(true);
            ActualizarResumenVisual();

            MessageBox.Show(
                "Producto registrado correctamente.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            if (existenciaActual <= stockMinimo)
            {
                MessageBox.Show(
                    $"Atención: la existencia ({existenciaActual}) es menor o igual al mínimo ({stockMinimo}). Debe reponer el producto.",
                    "Reponer producto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtMovimiento, "");

            if (!productoRegistrado)
            {
                MessageBox.Show(
                    "Debe registrar un producto antes de aplicar un movimiento.",
                    "Sin producto registrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!int.TryParse(txtMovimiento.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un número entero mayor que 0.");
                MessageBox.Show(
                    "Hay campos inválidos en el movimiento.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (rbtSalida.Checked)
            {
                if (cantidad > existenciaActual)
                {
                    errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia actual.");
                    MessageBox.Show(
                        "La cantidad de salida supera la existencia disponible.",
                        "Error en salida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    $"¿Confirmar la salida de {cantidad} unidad(es) de '{nombreProducto}'?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion != DialogResult.Yes)
                    return;

                existenciaActual -= cantidad;
            }
            else
            {
                existenciaActual += cantidad;
            }

            ActualizarResumenVisual();
            txtMovimiento.Clear();

            MessageBox.Show(
                "Movimiento aplicado correctamente.",
                "Movimiento registrado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            if (existenciaActual <= stockMinimo)
            {
                MessageBox.Show(
                    $"Producto por reponer: la existencia actual ({existenciaActual}) es menor o igual al mínimo ({stockMinimo}).",
                    "Reponer producto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();

            codigoActual = "";
            nombreProducto = "";
            costoUnitario = 0m;
            existenciaActual = 0;
            stockMinimo = 0;

            ConfigurarEstadoInicial();
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}