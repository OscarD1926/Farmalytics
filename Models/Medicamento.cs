using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmalytics.Models
{
    public class Medicamento
    {
        public int MedicamentoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime FechaVencimiento { get; set; }

        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; }

        public ICollection<RecetaMedicamento> RecetaMedicamentos { get; set; } = new List<RecetaMedicamento>();
    }
}
