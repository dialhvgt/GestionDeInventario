using System.Windows.Forms;

namespace GestionDeInventario
{
    partial class CategoriasForm
    {
        private DataGridView dgv;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;

        private void InitializeComponent()
        {
            this.dgv = new DataGridView();
            this.btnAgregar = new Button();
            this.btnEditar = new Button();
            this.btnEliminar = new Button();
            this.SuspendLayout();
            this.Text = "Gestión de Categorías";
            this.Width = 500;
            this.Height = 320;
            this.StartPosition = FormStartPosition.CenterParent;
            this.dgv.Dock = DockStyle.Top;
            this.dgv.Height = 200;
            this.dgv.AutoGenerateColumns = false;
            var col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Nombre";
            col.DataPropertyName = "Nombre";
            col.Width = 350;
            this.dgv.Columns.Add(col);
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect = false;
            this.btnAgregar.Left = 20;
            this.btnAgregar.Top = 220;
            this.btnAgregar.Text = "Agregar";
            this.btnEditar.Left = 110;
            this.btnEditar.Top = 220;
            this.btnEditar.Text = "Editar";
            this.btnEliminar.Left = 200;
            this.btnEliminar.Top = 220;
            this.btnEliminar.Text = "Eliminar";
            this.Controls.AddRange(new Control[] { this.dgv, this.btnAgregar, this.btnEditar, this.btnEliminar });
            this.ResumeLayout(false);
        }
    }
}
