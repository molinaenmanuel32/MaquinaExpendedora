using System;
using System.Linq;
using System.Windows.Forms;
using MQE.MQBD;

namespace MQE.CRUD
{
    public partial class frmCRUD : Form
    {
        MaquinaExpendedoraEntities db = new MaquinaExpendedoraEntities();
        ME productoSeleccionado = null;

        public frmCRUD()
        {
            InitializeComponent();
        }

        private void CRUD_Load(object sender, EventArgs e)
        {
           
            CargarProductos();
        }

        // CARGAR GRID
        private void CargarProductos()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = db.ME.ToList();
        }

        // LIMPIAR
        private void Limpiar()
        {
            txtId.Clear();
            txtCodigo.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            productoSeleccionado = null;
        }

        // AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtProducto.Text == "")
            {
                MessageBox.Show("Complete los campos");
                return;
            }

            if (db.ME.Any(p => p.Codigo == txtCodigo.Text))
            {
                MessageBox.Show("El código ya existe");
                return;
            }

            ME nuevo = new ME();

            nuevo.Codigo = txtCodigo.Text;
            nuevo.Producto = txtProducto.Text;

            decimal precio;
            decimal.TryParse(txtPrecio.Text, out precio);
            nuevo.Precio = precio;

            int cantidad;
            int.TryParse(txtCantidad.Text, out cantidad);
            nuevo.Cantidad = cantidad;

            db.ME.Add(nuevo);
            db.SaveChanges();

            MessageBox.Show("Producto agregado");

            CargarProductos();
            Limpiar();
        }

        // SELECCIONAR FILA
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            productoSeleccionado = (ME)dataGridView1.Rows[e.RowIndex].DataBoundItem;

            txtId.Text = productoSeleccionado.Id.ToString();
            txtCodigo.Text = productoSeleccionado.Codigo;
            txtProducto.Text = productoSeleccionado.Producto;
            txtPrecio.Text = productoSeleccionado.Precio.ToString();
            txtCantidad.Text = productoSeleccionado.Cantidad.ToString();
        }

        // ACTUALIZAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Ingrese un Id válido");
                return;
            }

            var producto = db.ME.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                MessageBox.Show("No existe un producto con ese Id");
                return;
            }

            producto.Codigo = txtCodigo.Text;
            producto.Producto = txtProducto.Text;

            decimal precio;
            decimal.TryParse(txtPrecio.Text, out precio);
            producto.Precio = precio;

            int cantidad;
            int.TryParse(txtCantidad.Text, out cantidad);
            producto.Cantidad = cantidad;

            db.SaveChanges();

            MessageBox.Show("Producto actualizado correctamente");

            CargarProductos();
        }


        // ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto");
                return;
            }

            db.ME.Remove(productoSeleccionado);
            db.SaveChanges();

            MessageBox.Show("Producto eliminado");

            CargarProductos();
            Limpiar();
        }

        // VER PRODUCTOS
        private void btnVer_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
