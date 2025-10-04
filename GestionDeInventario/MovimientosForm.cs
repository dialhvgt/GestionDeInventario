using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionDeInventario
{
    public partial class MovimientosForm : Form
    {
        public MovimientosForm()
        {
            InitializeComponent();
            btnRegistrar.Click += (s,e)=> RegisterMovement();
            btnRefrescar.Click += (s,e)=> RefreshGrid();
            RefreshGrid();
        }

        void RegisterMovement()
        {
            if (InventarioData.Productos.Count==0)
            {
                MessageBox.Show("No hay productos registrados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var dialog = new Form();
            dialog.Width = 420;
            dialog.Height = 300;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.Text = "Registrar movimiento";
            var lblProd = new Label();
            lblProd.Left = 10;
            lblProd.Top = 20;
            lblProd.Text = "Producto";
            var cmbProd = new ComboBox();
            cmbProd.Left = 120;
            cmbProd.Top = 20;
            cmbProd.Width = 260;
            cmbProd.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProd.DataSource = InventarioData.Productos.ToList();
            var lblTipo = new Label();
            lblTipo.Left = 10;
            lblTipo.Top = 60;
            lblTipo.Text = "Tipo";
            var cmbTipo = new ComboBox();
            cmbTipo.Left = 120;
            cmbTipo.Top = 60;
            cmbTipo.Width = 120;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Items.AddRange(new string[]{"Entrada","Salida"});
            cmbTipo.SelectedIndex = 0;
            var lblQty = new Label();
            lblQty.Left = 10;
            lblQty.Top = 100;
            lblQty.Text = "Cantidad";
            var nudQty = new NumericUpDown();
            nudQty.Left = 120;
            nudQty.Top = 100;
            nudQty.Width = 120;
            nudQty.Minimum = 1;
            nudQty.Maximum = 1000000;
            nudQty.Value = 1;
            var lblNote = new Label();
            lblNote.Left = 10;
            lblNote.Top = 140;
            lblNote.Text = "Nota";
            var txtNote = new TextBox();
            txtNote.Left = 120;
            txtNote.Top = 140;
            txtNote.Width = 260;
            var btnOk = new Button();
            btnOk.Text = "Registrar";
            btnOk.Left = 120;
            btnOk.Top = 190;
            btnOk.DialogResult = DialogResult.OK;
            var btnCancel = new Button();
            btnCancel.Text = "Cancelar";
            btnCancel.Left = 220;
            btnCancel.Top = 190;
            btnCancel.DialogResult = DialogResult.Cancel;
            dialog.Controls.AddRange(new Control[]{lblProd, cmbProd, lblTipo, cmbTipo, lblQty, nudQty, lblNote, txtNote, btnOk, btnCancel});
            if (dialog.ShowDialog()==DialogResult.OK)
            {
                var prod = (Producto)cmbProd.SelectedItem!;
                var isEntrada = cmbTipo.SelectedItem!.ToString() == "Entrada";
                var qty = (int)nudQty.Value;
                if (!isEntrada && prod.Cantidad < qty)
                {
                    MessageBox.Show("No hay suficiente stock para realizar esta salida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var mov = new Movimiento{ EsEntrada = isEntrada, Cantidad = qty, Nota = txtNote.Text };
                prod.Movimientos.Add(mov);
                prod.Cantidad += isEntrada? qty : -qty;
                MessageBox.Show("Movimiento registrado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid();
            }
        }

        void RefreshGrid()
        {
            var list = InventarioData.Productos.SelectMany(p=> p.Movimientos.Select(m=> new {
                ProductoNombre = p.Nombre,
                Fecha = m.Fecha.ToString("g"),
                Tipo = m.EsEntrada? "Entrada":"Salida",
                Cantidad = m.Cantidad
            })).OrderByDescending(x=> x.Fecha).ToList();
            dgv.DataSource = null;
            dgv.DataSource = list;
        }
    }
}
