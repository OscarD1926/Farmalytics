using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Farmalytics.Data;
using Farmalytics.Models;

class Program
{
    static void Main(string[] args)
    {
        using var context = new FarmalyticsContext();

        int opcion = -1;
        while (opcion != 6)
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ FARMALYTICS =====");
            Console.WriteLine("1. Agregar Cliente");
            Console.WriteLine("2. Agregar Proveedor");
            Console.WriteLine("3. Agregar Medicamento");
            Console.WriteLine("4. Registrar Receta Médica");
            Console.WriteLine("5. Listar Recetas de un Cliente");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Mensaje("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1: AgregarCliente(context); break;
                case 2: AgregarProveedor(context); break;
                case 3: AgregarMedicamento(context); break;
                case 4: RegistrarReceta(context); break;
                case 5: ListarRecetasCliente(context); break;
                case 6: Console.WriteLine("Saliendo..."); break;
                default: Mensaje("Opción no válida."); break;
            }

            if (opcion != 6) Pausa();
        }
    }

    
    static void Pausa()
    {
        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }

    static void Mensaje(string msg)
    {
        Console.WriteLine($"{msg}");
    }

    static string ReadText(string prompt, bool required = true)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var s = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!required || !string.IsNullOrWhiteSpace(s)) return s;
            Console.WriteLine("Este campo es obligatorio.");
        }
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out var n) && n >= min && n <= max) return n;
            Console.WriteLine("Valor numérico inválido.");
        }
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out var d)) return d;
            Console.WriteLine("Fecha inválida.");
        }
    }

    // ===================== Clientes =====================
    static void AgregarCliente(FarmalyticsContext context)
    {
        var nombre = ReadText("Nombre");
        var cedula = ReadText("Cédula");
        var email = ReadText("Email");
        var telefono = ReadText("Teléfono");

        var cliente = new Cliente { Nombre = nombre, Cedula = cedula, Email = email, Telefono = telefono };
        context.Clientes.Add(cliente);
        context.SaveChanges();
        Console.WriteLine("Cliente agregado exitosamente.");
    }

    // ===================== Proveedores =====================
    static void AgregarProveedor(FarmalyticsContext context)
    {
        var nombre = ReadText("Nombre");
        var cedula = ReadText("Cédula");
        var email = ReadText("Email");
        var telefono = ReadText("Teléfono");

        var proveedor = new Proveedor { Nombre = nombre, Cedula = cedula, Email = email, Telefono = telefono };
        context.Proveedores.Add(proveedor);
        context.SaveChanges();
        Console.WriteLine("Proveedor agregado exitosamente.");
    }

    // ===================== Medicamentos =====================
    static void AgregarMedicamento(FarmalyticsContext context)
    {
        var nombre = ReadText("Nombre");
        var stock = ReadInt("Stock", 0);
        var fechaVenc = ReadDate("Fecha de vencimiento");
        var proveedorId = ReadInt("ID del Proveedor", 1);

       
        var proveedor = context.Proveedores.Find(proveedorId);
        if (proveedor == null)
        {
            Mensaje("Proveedor no existe. Cree el proveedor primero.");
            return;
        }

        var medicamento = new Medicamento
        {
            Nombre = nombre,
            Stock = stock,
            FechaVencimiento = fechaVenc,
            ProveedorId = proveedorId
        };

        context.Medicamentos.Add(medicamento);
        context.SaveChanges();
        Console.WriteLine("Medicamento agregado exitosamente.");
    }

    // ===================== Recetas Médicas =====================
    static void RegistrarReceta(FarmalyticsContext context)
    {
        var clienteId = ReadInt("ID del Cliente", 1);
        var cliente = context.Clientes.Find(clienteId);
        if (cliente == null)
        {
            Mensaje("Cliente no existe. Cree el cliente primero.");
            return;
        }

        var medico = ReadText("Nombre del Médico");
        var fecha = ReadDate("Fecha de emisión");

        var receta = new RecetaMedica
        {
            ClienteId = clienteId,
            Medico = medico,
            FechaEmision = fecha
        };

        context.RecetasMedicas.Add(receta);
        context.SaveChanges(); 

        Console.WriteLine("Agregue medicamentos a la receta (use 0 para terminar).");
        while (true)
        {
            var medicamentoId = ReadInt("ID del Medicamento (0 para finalizar)", 0);
            if (medicamentoId == 0) break;

            var med = context.Medicamentos.Find(medicamentoId);
            if (med == null)
            {
                Mensaje("Medicamento no existe.");
                continue;
            }

            var cantidad = ReadInt("Cantidad", 1);

            var rm = new RecetaMedicamento
            {
                RecetaMedicaId = receta.RecetaMedicaId,
                MedicamentoId = medicamentoId,
                Cantidad = cantidad
            };

            context.RecetaMedicamentos.Add(rm);
            context.SaveChanges();
            Console.WriteLine("Medicamento agregado a la receta.");
        }

        Console.WriteLine("Receta registrada exitosamente.");
    }

    static void ListarRecetasCliente(FarmalyticsContext context)
    {
        var clienteId = ReadInt("ID del Cliente", 1);

        var recetas = context.RecetasMedicas
            .Where(r => r.ClienteId == clienteId)
            .Include(r => r.RecetaMedicamentos)
                .ThenInclude(rm => rm.Medicamento)
            .OrderByDescending(r => r.FechaEmision)
            .ToList();

        if (!recetas.Any())
        {
            Mensaje("No se encontraron recetas para este cliente.");
            return;
        }

        Console.WriteLine($"\nRecetas del cliente #{clienteId}:");
        foreach (var r in recetas)
        {
            Console.WriteLine($"\nReceta #{r.RecetaMedicaId} | Fecha: {r.FechaEmision:yyyy-MM-dd} | Médico: {r.Medico}");
            if (r.RecetaMedicamentos.Count == 0)
            {
                Console.WriteLine("   (sin medicamentos)");
                continue;
            }

            foreach (var rm in r.RecetaMedicamentos)
            {
                Console.WriteLine($"   - {rm.Medicamento?.Nombre ?? "(Eliminado)"} x {rm.Cantidad}");
            }
        }
    }
}
