using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionDeInventario
{
    public partial class ProductosForm : Form
    {
        public ProductosForm()
        {
            InitializeComponent();
            RefreshGrid();
            btnAgregar.Click += (s,e)=> ShowProductEditor();
            btnEditar.Click += (s,e)=> {
                if (dgv.CurrentRow==null) return;
                var prod = (ProductoView)dgv.CurrentRow.DataBoundItem!;
                var p = InventarioData.Productos.First(x=>x.Id==prod.Id);
                ShowProductEditor(p);
            };
            btnEliminar.Click += (s,e)=> {
                if (dgv.CurrentRow==null) return;
                var prod = (ProductoView)dgv.CurrentRow.DataBoundItem!;
                var p = InventarioData.Productos.First(x=>x.Id==prod.Id);
                var res = MessageBox.Show($"¿Eliminar el producto '{p.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res==DialogResult.Yes)
                {
                    InventarioData.Productos.Remove(p);
                    RefreshGrid();
                }
            };
            btnHistorial.Click += (s,e)=> {
                if (dgv.CurrentRow==null) return;
                var prod = (ProductoView)dgv.CurrentRow.DataBoundItem!;
                var p = InventarioData.Productos.First(x=>x.Id==prod.Id);
                var f = new HistorialForm(p);
                f.ShowDialog();
            };
        }

        void ShowProductEditor(Producto? producto = null)
        {
            var dialog = new Form();
            dialog.Width = 400;
            dialog.Height = 300;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.Text = producto==null?"Agregar producto":"Editar producto";
            var lblName = new Label();
            lblName.Left = 10;
            lblName.Top = 20;
            lblName.Text = "Nombre";
            var txtName = new TextBox();
            txtName.Left = 120;
            txtName.Top = 20;
            txtName.Width = 240;
            txtName.Text = producto?.Nombre ?? string.Empty;
            var lblCat = new Label();
            lblCat.Left = 10;
            lblCat.Top = 60;
            lblCat.Text = "Categoría";
            var cmbCat = new ComboBox();
            cmbCat.Left = 120;
            cmbCat.Top = 60;
            cmbCat.Width = 240;
            cmbCat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCat.DataSource = InventarioData.Categorias.ToList();
            var lblPrice = new Label();
            lblPrice.Left = 10;
            lblPrice.Top = 100;
            lblPrice.Text = "Precio unitario";
            var nudPrice = new NumericUpDown();
            nudPrice.Left = 120;
            nudPrice.Top = 100;
            nudPrice.Width = 120;
            nudPrice.DecimalPlaces = 2;
            nudPrice.Minimum = 0;
            nudPrice.Maximum = 1000000;
            nudPrice.Value = producto!=null?producto.PrecioUnitario:0;
            var lblQty = new Label();
            lblQty.Left = 10;
            lblQty.Top = 140;
            lblQty.Text = "Cantidad inicial";
            var nudQty = new NumericUpDown();
            nudQty.Left = 120;
            nudQty.Top = 140;
            nudQty.Width = 120;
            nudQty.Minimum = 0;
            nudQty.Maximum = 1000000;
            nudQty.Value = producto!=null?producto.Cantidad:0;
            var btnOk = new Button();
            btnOk.Text = "Guardar";
            btnOk.Left = 120;
            btnOk.Top = 190;
            btnOk.DialogResult = DialogResult.OK;
            var btnCancel = new Button();
            btnCancel.Text = "Cancelar";
            btnCancel.Left = 220;
            btnCancel.Top = 190;
            btnCancel.DialogResult = DialogResult.Cancel;
            dialog.Controls.AddRange(new Control[]{lblName, txtName, lblCat, cmbCat, lblPrice, nudPrice, lblQty, nudQty, btnOk, btnCancel});
            if (InventarioData.Categorias.Count==0)
            {
                MessageBox.Show("Debe crear al menos una categoría antes de agregar productos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dialog.ShowDialog()==DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("El nombre no puede estar vacío.");
                    return;
                }
                if (cmbCat.SelectedItem==null)
                {
                    MessageBox.Show("Debe seleccionar una categoría.");
                    return;
                }
                if (nudPrice.Value <= 0)
                {
                    MessageBox.Show("El precio debe ser mayor que cero.");
                    return;
                }
                if (producto==null)
                {
                    var p = new Producto
                    {
                        Nombre = txtName.Text.Trim(),
                        Categoria = (Categoria)cmbCat.SelectedItem,
                        PrecioUnitario = nudPrice.Value,
                        Cantidad = (int)nudQty.Value
                    };
                    InventarioData.Productos.Add(p);
                }
                else
                {
                    producto.Nombre = txtName.Text.Trim();
                    producto.Categoria = (Categoria)cmbCat.SelectedItem;
                    producto.PrecioUnitario = nudPrice.Value;
                    if (producto.Movimientos.Count==0)
                        producto.Cantidad = (int)nudQty.Value;
                }
                RefreshGrid();
            }
        }

        void RefreshGrid()
        {
            dgv.DataSource = null;
            var list = InventarioData.Productos.Select(p=> new ProductoView { Id = p.Id, Nombre = p.Nombre, CategoriaNombre = p.Categoria.Nombre, PrecioUnitario = p.PrecioUnitario, Cantidad = p.Cantidad }).ToList();
            dgv.DataSource = list;
        }

        class ProductoView
        {
            public Guid Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public string CategoriaNombre { get; set; } = string.Empty;
            public decimal PrecioUnitario { get; set; }
            public int Cantidad { get; set; }
        }
    }
}
