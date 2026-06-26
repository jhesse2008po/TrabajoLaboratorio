using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtProducto.Text == "" ||
               txtCantidad.Text == "" ||
               txtPrecio.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            int cantidad;
            double precio;

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Ingrese una cantidad válida.");
                return;
            }

            if (!double.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }

            double subtotal = cantidad * precio;

            dgvVentas.Rows.Add(
                txtProducto.Text,
                cantidad,
                precio,
                subtotal
            );

            CalcularTotales();

            txtProducto.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();

            txtProducto.Focus();
        }

        private void CalcularTotales()
        {
            double valorVenta = 0;

            foreach (DataGridViewRow fila in dgvVentas.Rows)
            {
                if (fila.Cells[3].Value != null)
                {
                    valorVenta += Convert.ToDouble(fila.Cells[3].Value);
                }
            }

            double igv = valorVenta * 0.18;
            double total = valorVenta + igv;

            txtValorVenta.Text = valorVenta.ToString("0.00");
            txtIGV.Text = igv.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtProducto.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();

            txtValorVenta.Clear();
            txtIGV.Clear();
            txtTotal.Clear();

            dgvVentas.Rows.Clear();

            txtProducto.Focus();
        }
    }
}


