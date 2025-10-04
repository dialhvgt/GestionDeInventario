using System.Windows.Forms;

namespace GestionDeInventario
{
    partial class MainForm
    {
        private Button btnCategorias;
        private Button btnProductos;
        private Button btnMovimientos;
        private Button btnActualizar;
        private Label lblProductos;
        private Label lblCategorias;
        private Label lblValor;
        private Label lblMayorStock;

        private void InitializeComponent()
        {
            this.btnCategorias = new Button();
            this.btnProductos = new Button();
            this.btnMovimientos = new Button();
            this.btnActualizar = new Button();
            this.lblProductos = new Label();
            this.lblCategorias = new Label();
            this.lblValor = new Label();
            this.lblMayorStock = new Label();
            this.SuspendLayout();
            this.Text = "GestionDeInventario - Dashboard";
            this.Width = 600;
            this.Height = 350;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.btnCategorias.Left = 20;
            this.btnCategorias.Top = 20;
            this.btnCategorias.Width = 120;
            this.btnCategorias.Text = "Categorías";
            this.btnProductos.Left = 20;
            this.btnProductos.Top = 60;
            this.btnProductos.Width = 120;
            this.btnProductos.Text = "Productos";
            this.btnMovimientos.Left = 20;
            this.btnMovimientos.Top = 100;
            this.btnMovimientos.Width = 120;
            this.btnMovimientos.Text = "Movimientos";
            this.btnActualizar.Left = 160;
            this.btnActualizar.Top = 20;
            this.btnActualizar.Width = 140;
            this.btnActualizar.Text = "Actualizar KPIs";
            this.lblProductos.Left = 160;
            this.lblProductos.Top = 70;
            this.lblProductos.Width = 380;
            this.lblProductos.Height = 20;
            this.lblCategorias.Left = 160;
            this.lblCategorias.Top = 100;
            this.lblCategorias.Width = 380;
            this.lblCategorias.Height = 20;
            this.lblValor.Left = 160;
            this.lblValor.Top = 130;
            this.lblValor.Width = 380;
            this.lblValor.Height = 20;
            this.lblMayorStock.Left = 160;
            this.lblMayorStock.Top = 160;
            this.lblMayorStock.Width = 380;
            this.lblMayorStock.Height = 40;
            this.Controls.AddRange(new Control[] { this.btnCategorias, this.btnProductos, this.btnMovimientos, this.btnActualizar, this.lblProductos, this.lblCategorias, this.lblValor, this.lblMayorStock });
            this.ResumeLayout(false);
        }
    }
}
