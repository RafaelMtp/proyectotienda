using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Windows.Forms;
using DATOS;
using POJOS;
namespace ProyectoProductos
{
    public partial class Form1 : Form
    {
        private int r = 0;
        private clsDaoProductos dao = new clsDaoProductos(); // Una sola instancia

        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
            txtCodigoBarras.Focus(); // Foco listo desde el inicio
        }

        private void ConfigurarGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("CodigoBarras", "Código de Barras");
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Descripcion", "Descripción");
            dataGridView1.Columns.Add("Categoria", "Categoría");
            dataGridView1.Columns.Add("Precio", "Precio");
            dataGridView1.Columns.Add("Stock", "Stock");
            dataGridView1.Columns.Add("Proveedor", "Proveedor");
            dataGridView1.Columns.Add("Descontinuado", "Descontinuado");

            // Ajustar anchos
            dataGridView1.Columns["Id"].Width = 50;
            dataGridView1.Columns["CodigoBarras"].Width = 130;
            dataGridView1.Columns["Nombre"].Width = 110;
            dataGridView1.Columns["Precio"].Width = 70;
            dataGridView1.Columns["Stock"].Width = 60;
            dataGridView1.Columns["Descontinuado"].Width = 85;
        }

        // EVENTO CLAVE: KeyDown + SuppressKeyPress
        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                string codigo = txtCodigoBarras.Text.Trim();

                if (string.IsNullOrEmpty(codigo))
                {
                    MessageBox.Show("Ingrese un código de barras.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                clsProductos p = dao.ObtenerProductoPorCodigo(codigo);

                if (p == null)
                {
                    MessageBox.Show("Producto NO encontrado", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dataGridView1.Rows.Add(
                        p.Id,
                        p.CodigoBarras,
                        p.Nombre,
                        p.Descripcion,
                        p.Categoria,
                        p.Precio.ToString("C2"),
                        p.Stock,
                        p.Proveedor,
                        p.Descontinuado ? "Sí" : "No"
                    );
                    r++;
                }

                txtCodigoBarras.Clear();
                txtCodigoBarras.Focus();
            }
        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto de la lista", "Seleccione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            if (dao.DescontinuarProducto(id))
            {
                dataGridView1.SelectedRows[0].Cells["Descontinuado"].Value = "Sí";
                MessageBox.Show("Producto descontinuado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al descontinuar producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eventos vacíos (puedes eliminarlos si no los usas)
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}