using System.Windows.Forms;

namespace GestionDeInventario
{
    partial class MovimientosForm
    {
        private DataGridView dgv;
        private Button btnRegistrar;
        private Button btnRefrescar;

        private void InitializeComponent()
        {
            this.dgv = new DataGridView();
            this.btnRegistrar = new Button();
            this.btnRefrescar = new Button();
            this.SuspendLayout();
            this.Text = "Movimientos de Inventario";
            this.Width = 700;
            this.Height = 420;
            this.StartPosition = FormStartPosition.CenterParent;
            this.dgv.Dock = DockStyle.Top;
            this.dgv.Height = 220;
            this.dgv.AutoGenerateColumns = false;
            var c1 = new DataGridViewTextBoxColumn();
            c1.HeaderText = "Producto";
            c1.DataPropertyName = "ProductoNombre";
            c1.Width = 250;
            var c2 = new DataGridViewTextBoxColumn();
            c2.HeaderText = "Fecha";
            c2.DataPropertyName = "Fecha";
            c2.Width = 180;
            var c3 = new DataGridViewTextBoxColumn();
            c3.HeaderText = "Tipo";
            c3.DataPropertyName = "Tipo";
            c3.Width = 80;
            var c4 = new DataGridViewTextBoxColumn();
            c4.HeaderText = "Cantidad";
            c4.DataPropertyName = "Cantidad";
            c4.Width = 80;
            this.dgv.Columns.AddRange(new DataGridViewColumn[] { c1, c2, c3, c4 });
            this.btnRegistrar.Left = 20;
            this.btnRegistrar.Top = 240;
            this.btnRegistrar.Text = "Registrar movimiento";
            this.btnRefrescar.Left = 180;
            this.btnRefrescar.Top = 240;
            this.btnRefrescar.Text = "Refrescar listado";
            this.Controls.AddRange(new Control[] { this.dgv, this.btnRegistrar, this.btnRefrescar });
            this.ResumeLayout(false);
        }
    }
}
