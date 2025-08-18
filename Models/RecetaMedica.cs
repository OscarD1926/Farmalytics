using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmalytics.Models
{
    public class RecetaMedica
    {
        public int RecetaMedicaId { get; set; }
        public DateTime FechaEmision { get; set; } = DateTime.Now;
        public string Medico { get; set; } = string.Empty;

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public ICollection<RecetaMedicamento> RecetaMedicamentos { get; set; } = new List<RecetaMedicamento>();
    }
}
