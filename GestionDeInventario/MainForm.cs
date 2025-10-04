using System;
using System.Windows.Forms;

namespace GestionDeInventario
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            if (InventarioData.Categorias.Count == 0 && InventarioData.Productos.Count == 0)
            {
                var cat = new Categoria { Nombre = "Abarrotes" };
                InventarioData.Categorias.Add(cat);
                var p = new Producto { Nombre = "Detergente Ariel", Categoria = cat, PrecioUnitario = 25.5m, Cantidad = 150 };
                InventarioData.Productos.Add(p);
            }
            UpdateKPIs();
            btnCategorias.Click += (s,e)=> { var f = new CategoriasForm(); f.ShowDialog(); UpdateKPIs(); };
            btnProductos.Click += (s,e)=> { var f = new ProductosForm(); f.ShowDialog(); UpdateKPIs(); };
            btnMovimientos.Click += (s,e)=> { var f = new MovimientosForm(); f.ShowDialog(); UpdateKPIs(); };
            btnActualizar.Click += (s,e)=> UpdateKPIs();
        }

        private void UpdateKPIs()
        {
            lblProductos.Text = $"Productos registrados: {InventarioData.Productos.Count}";
            lblCategorias.Text = $"Categorías registradas: {InventarioData.Categorias.Count}";
            lblValor.Text = $"Valor total del inventario: Q{InventarioData.ValorTotalInventario():N2}";

            var best = InventarioData.ProductoConMayorStock();

            if (best != null)
                lblMayorStock.Text = $"Producto con mayor stock: '{best.Nombre}' ({best.Cantidad} unidades)";
            else
                lblMayorStock.Text = "Producto con mayor stock: -";
        }
    }
}
