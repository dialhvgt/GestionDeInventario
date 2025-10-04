using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionDeInventario
{
    public partial class CategoriasForm : Form
    {
        public CategoriasForm()
        {
            InitializeComponent();
            RefreshGrid();
            btnAgregar.Click += (s,e)=> {
                var name = Prompt.ShowDialog("Nombre de la categoría:", "Agregar categoría");
                if (!string.IsNullOrWhiteSpace(name))
                {
                    InventarioData.Categorias.Add(new Categoria { Nombre = name.Trim() });
                    RefreshGrid();
                }
            };
            btnEditar.Click += (s,e)=> {
                if (dgv.CurrentRow==null) return;
                var cat = (Categoria)dgv.CurrentRow.DataBoundItem!;
                var name = Prompt.ShowDialog("Editar nombre:", "Editar categoría", cat.Nombre);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    cat.Nombre = name.Trim();
                    RefreshGrid();
                }
            };
            btnEliminar.Click += (s,e)=> {
                if (dgv.CurrentRow==null) return;
                var cat = (Categoria)dgv.CurrentRow.DataBoundItem!;
                var used = InventarioData.Productos.Any(p=>p.Categoria.Id==cat.Id);
                if (used)
                {
                    MessageBox.Show("No se puede eliminar la categoría porque tiene productos asociados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var res = MessageBox.Show($"¿Eliminar la categoría '{cat.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res==DialogResult.Yes)
                {
                    InventarioData.Categorias.Remove(cat);
                    RefreshGrid();
                }
            };
        }

        void RefreshGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = InventarioData.Categorias.Select(c=>c).ToList();
        }
    }
}
