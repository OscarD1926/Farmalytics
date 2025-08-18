using Farmalytics.Models;
using System;
using System.Collections.Generic;
namespace Farmalytics.Models
{
    public class Venta
{
    public int VentaId { get; set; }
    public int ClienteId { get; set; }
    public int MedicamentoId { get; set; }
    public int Cantidad { get; set; }
    public DateTime Fecha { get; set; }

    
    public Cliente Cliente { get; set; }
    public Medicamento Medicamento { get; set; }
}
}

