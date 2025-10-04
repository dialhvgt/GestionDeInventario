using System.Windows.Forms;

namespace GestionDeInventario
{
    partial class ProductosForm
    {
        private DataGridView dgv;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnHistorial;

        private void InitializeComponent()
        {
            this.dgv = new DataGridView();
            this.btnAgregar = new Button();
            this.btnEditar = new Button();
            this.btnEliminar = new Button();
            this.btnHistorial = new Button();
            this.SuspendLayout();
            this.Text = "Gestión de Productos";
            this.Width = 800;
            this.Height = 420;
            this.StartPosition = FormStartPosition.CenterParent;
            this.dgv.Dock = DockStyle.Top;
            this.dgv.Height = 220;
            this.dgv.AutoGenerateColumns = false;
            var col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Nombre";
            col1.DataPropertyName = "Nombre";
            col1.Width = 250;
            var col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Categoría";
            col2.DataPropertyName = "CategoriaNombre";
            col2.Width = 200;
            var col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "Precio";
            col3.DataPropertyName = "PrecioUnitario";
            col3.Width = 90;
            var col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Cantidad";
            col4.DataPropertyName = "Cantidad";
            col4.Width = 90;
            this.dgv.Columns.AddRange(new DataGridViewColumn[] { col1, col2, col3, col4 });
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect = false;
            this.btnAgregar.Left = 20;
            this.btnAgregar.Top = 240;
            this.btnAgregar.Text = "Agregar";
            this.btnEditar.Left = 110;
            this.btnEditar.Top = 240;
            this.btnEditar.Text = "Editar";
            this.btnEliminar.Left = 200;
            this.btnEliminar.Top = 240;
            this.btnEliminar.Text = "Eliminar";
            this.btnHistorial.Left = 290;
            this.btnHistorial.Top = 240;
            this.btnHistorial.Text = "Ver historial";
            this.Controls.AddRange(new Control[] { this.dgv, this.btnAgregar, this.btnEditar, this.btnEliminar, this.btnHistorial });
            this.ResumeLayout(false);
        }
    }
}
