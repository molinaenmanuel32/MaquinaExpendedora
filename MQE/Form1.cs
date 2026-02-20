using MQE.CRUD;
using MQE.MQBD;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MQE
{
    public partial class Form1 : Form
    {
        MaquinaExpendedoraEntities db = new MaquinaExpendedoraEntities();
        string codigoActual = "";

        ME productoSeleccionado = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label28.Text = "";
            lblProductos.Text = "";
            lblPrecio.Text = "";
            lblCantidad.Text = "";
            lblDevuelto.Text = "";
            label31.Text = "";
            pictureBoxShow.Image = null;
            progressBar1.Value = 0;
            txtCantidad.Text = "1";
        }

        private void AgregarCodigo(string valor)
        {
            codigoActual += valor;
            label28.Text = codigoActual;

            if (codigoActual.Length == 2)
            {
                BuscarProducto(codigoActual);
                codigoActual = "";
            }
        }

        private void BuscarProducto(string codigo)
        {
            var producto = db.ME.FirstOrDefault(p => p.Codigo == codigo);

            productoSeleccionado = producto;

            if (producto != null)
            {
                lblProductos.Text = producto.Producto;
                lblPrecio.Text = "Precio: " + producto.Precio.ToString("C");
                lblCantidad.Text = "Cantidad: " + producto.Cantidad;

                MostrarImagenDesdePanel(codigo);
                ValidarSaldo();
            }
            else
            {
                lblProductos.Text = "No existe";
                lblPrecio.Text = "";
                lblCantidad.Text = "";
                pictureBoxShow.Image = null;
            }
        }

        private void MostrarImagenDesdePanel(string codigo)
        {
            switch (codigo)
            {
                case "A1": pictureBoxShow.Image = pictureBox1.BackgroundImage; break;
                case "A2": pictureBoxShow.Image = pictureBox2.BackgroundImage; break;
                case "B1": pictureBoxShow.Image = pictureBox3.BackgroundImage; break;

                case "B2": pictureBoxShow.Image = pictureBox4.BackgroundImage; break;
                case "A3": pictureBoxShow.Image = pictureBox5.BackgroundImage; break;
                case "B3": pictureBoxShow.Image = pictureBox6.BackgroundImage; break;

                case "A4": pictureBoxShow.Image = pictureBox7.BackgroundImage; break;
                case "B4": pictureBoxShow.Image = pictureBox8.BackgroundImage; break;
                case "C1": pictureBoxShow.Image = pictureBox9.BackgroundImage; break;

                case "C2": pictureBoxShow.Image = pictureBox10.BackgroundImage; break;
                case "C3": pictureBoxShow.Image = pictureBox11.BackgroundImage; break;
                case "C4": pictureBoxShow.Image = pictureBox12.BackgroundImage; break;

                default: pictureBoxShow.Image = null; break;
            }
        }

        private int ObtenerCantidad()
        {
            int cantidad = 1;
            int.TryParse(txtCantidad.Text, out cantidad);

            if (cantidad <= 0)
                cantidad = 1;

            return cantidad;
        }

        private void txtPago_TextChanged(object sender, EventArgs e)
        {
            ValidarSaldo();
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            ValidarSaldo();
        }

        private void ValidarSaldo()
        {
            if (productoSeleccionado == null) return;

            decimal pago = 0;
            decimal.TryParse(txtPago.Text, out pago);

            int cantidadDeseada = ObtenerCantidad();
            decimal total = productoSeleccionado.Precio * cantidadDeseada;

            if (pago <= 0)
            {
                lblDevuelto.Text = "";
                return;
            }

            if (pago < total)
            {
                lblDevuelto.Text = "Saldo insuficiente. Total: " + total.ToString("C");
            }
            else if (pago == total)
            {
                lblDevuelto.Text = "Saldo exacto";
            }
            else
            {
                decimal cambio = pago - total;
                lblDevuelto.Text = "Cambio: " + cambio.ToString("C");
            }
        }

        private void BloquearControles(bool bloquear)
        {
            foreach (Control c in this.Controls) 
                c.Enabled = !bloquear;

            progressBar1.Enabled = true;
        }

        private async void btnPagar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto");
                return;
            }

            int cantidadDeseada = ObtenerCantidad();

            decimal pago = 0;
            decimal.TryParse(txtPago.Text, out pago);

            decimal total = productoSeleccionado.Precio * cantidadDeseada;

            if (pago < total)
            {
                MessageBox.Show("Pago insuficiente");
                return;
            }

            BloquearControles(true);

            progressBar1.Value = 0;
            label31.Text = "Procesando compra...";

            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                await Task.Delay(150);
            }

            if (productoSeleccionado.Cantidad >= cantidadDeseada)
            {
                decimal cambio = pago - total;

                productoSeleccionado.Cantidad -= cantidadDeseada;
                db.SaveChanges();

                lblCantidad.Text = "Cantidad: " + productoSeleccionado.Cantidad;
                label31.Text = "✅ Compra aprobada";

                if (cambio > 0)
                    MessageBox.Show("Cambio: " + cambio.ToString("C"));
            }
            else
            {
                label31.Text = "❌ No tenemos en stock";
            }

            txtPago.Clear();

            BloquearControles(false);
        }
      
        private void btnA_Click(object sender, EventArgs e) => AgregarCodigo("A");
        private void btnB_Click(object sender, EventArgs e) => AgregarCodigo("B");
        private void btnC_Click(object sender, EventArgs e) => AgregarCodigo("C");

        private void btn1_Click(object sender, EventArgs e) => AgregarCodigo("1");
        private void btn2_Click(object sender, EventArgs e) => AgregarCodigo("2");
        private void btn3_Click(object sender, EventArgs e) => AgregarCodigo("3");
        private void btn4_Click(object sender, EventArgs e) => AgregarCodigo("4");

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            frmCRUD frm = new frmCRUD();
            frm.Show();
        }

        private void pictureBoxShow_Click(object sender, EventArgs e)
        {

        }
    }
}
