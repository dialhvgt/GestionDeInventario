using System.Linq;
using System.Windows.Forms;

namespace GestionDeInventario
{
    public partial class HistorialForm : Form
    {
        public HistorialForm(Producto producto)
        {
            InitializeComponent(producto);
        }
    }
}
