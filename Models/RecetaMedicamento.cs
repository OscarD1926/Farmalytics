using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmalytics.Models
{
    public class RecetaMedicamento
    {
        public int RecetaMedicaId { get; set; }
        public RecetaMedica RecetaMedica { get; set; }

        public int MedicamentoId { get; set; }
        public Medicamento Medicamento { get; set; }

        public int Cantidad { get; set; }
    }
}
