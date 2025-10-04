using System.Linq;
using System.Windows.Forms;

namespace GestionDeInventario
{
    partial class HistorialForm
    {
        private DataGridView dgv;

        private void InitializeComponent(Producto producto)
        {
            this.dgv = new DataGridView();
            this.SuspendLayout();
            this.Text = $"Historial - {producto.Nombre}";
            this.Width = 600;
            this.Height = 400;
            this.StartPosition = FormStartPosition.CenterParent;
            this.dgv.Dock = DockStyle.Fill;
            this.dgv.AutoGenerateColumns = true;
            this.dgv.DataSource = producto.Movimientos.Select(m=> new { Fecha = m.Fecha, Tipo = m.EsEntrada? "Entrada":"Salida", Cantidad = m.Cantidad, Nota = m.Nota }).ToList();
            this.Controls.Add(this.dgv);
            this.ResumeLayout(false);
        }
    }
}
