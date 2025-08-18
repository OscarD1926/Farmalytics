using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;  // 🔹 Necesario para usar Include
using Farmalytics.Data;
using Farmalytics.Models;

class Program
{
    static void Main(string[] args)
    {
        using var db = new FarmalyticsContext();

        string opcion = "";
        while (opcion != "7")
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ FARMALYTICS =====");
            Console.WriteLine("1. Agregar Cliente");
            Console.WriteLine("2. Agregar Proveedor");
            Console.WriteLine("3. Agregar Medicamento");
            Console.WriteLine("4. Registrar Receta Médica");
            Console.WriteLine("5. Registrar Venta");
            Console.WriteLine("6. Listar Ventas");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1": AgregarCliente(db); break;
                case "2": AgregarProveedor(db); break;
                case "3": AgregarMedicamento(db); break;
                case "4": RegistrarReceta(db); break;
                case "5": RegistrarVenta(db); break;
                case "6": ListarVentas(db); break;
                case "7": Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }

            if (opcion != "7")
            {
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }
    }

    // === Helpers ===
    static string ReadText(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out var n) && n >= min && n <= max) return n;
            Console.WriteLine("Número inválido.");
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

    // === Clientes ===
    static void AgregarCliente(FarmalyticsContext db)
    {
        var nombre = ReadText("Nombre");
        var cedula = ReadText("Cédula");
        var email = ReadText("Email");
        var telefono = ReadText("Teléfono");

        db.Clientes.Add(new Cliente { Nombre = nombre, Cedula = cedula, Email = email, Telefono = telefono });
        db.SaveChanges();
        Console.WriteLine("Cliente agregado.");
    }

    // === Proveedores ===
    static void AgregarProveedor(FarmalyticsContext db)
    {
        var nombre = ReadText("Nombre");
        var cedula = ReadText("Cédula");
        var email = ReadText("Email");
        var telefono = ReadText("Teléfono");

        db.Proveedores.Add(new Proveedor { Nombre = nombre, Cedula = cedula, Email = email, Telefono = telefono });
        db.SaveChanges();
        Console.WriteLine("Proveedor agregado.");
    }

    // === Medicamentos ===
    static void AgregarMedicamento(FarmalyticsContext db)
    {
        var nombre = ReadText("Nombre");
        var stock = ReadInt("Stock", 0);
        var fechaVenc = ReadDate("Fecha de vencimiento");
        var proveedorId = ReadInt("ID del Proveedor");

        if (db.Proveedores.Find(proveedorId) == null)
        {
            Console.WriteLine("El proveedor no existe.");
            return;
        }

        db.Medicamentos.Add(new Medicamento
        {
            Nombre = nombre,
            Stock = stock,
            FechaVencimiento = fechaVenc,
            ProveedorId = proveedorId
        });
        db.SaveChanges();
        Console.WriteLine("Medicamento agregado.");
    }

    // === Recetas ===
    static void RegistrarReceta(FarmalyticsContext db)
    {
        var clienteId = ReadInt("ID del Cliente");
        if (db.Clientes.Find(clienteId) == null)
        {
            Console.WriteLine("Cliente no existe.");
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
        db.RecetasMedicas.Add(receta);
        db.SaveChanges();

        Console.WriteLine("Receta registrada.");
    }

    // === Ventas ===
    static void RegistrarVenta(FarmalyticsContext db)
    {
        var clienteId = ReadInt("ID del Cliente");
        if (db.Clientes.Find(clienteId) == null)
        {
            Console.WriteLine("Cliente no existe.");
            return;
        }

        var medicamentoId = ReadInt("ID del Medicamento");
        var medicamento = db.Medicamentos.Find(medicamentoId);
        if (medicamento == null)
        {
            Console.WriteLine("Medicamento no existe.");
            return;
        }

        var cantidad = ReadInt("Cantidad", 1);
        if (medicamento.Stock < cantidad)
        {
            Console.WriteLine("Stock insuficiente.");
            return;
        }

        medicamento.Stock -= cantidad;

        db.Ventas.Add(new Venta
        {
            ClienteId = clienteId,
            MedicamentoId = medicamentoId,
            Cantidad = cantidad,
            Fecha = DateTime.Now
        });

        db.SaveChanges();
        Console.WriteLine("Venta registrada.");
    }

    static void ListarVentas(FarmalyticsContext db)
    {
        var ventas = db.Ventas
                       .Include(v => v.Cliente)
                       .Include(v => v.Medicamento)
                       .ToList();

        if (!ventas.Any())
        {
            Console.WriteLine("No hay ventas registradas.");
            return;
        }

        Console.WriteLine("===== LISTA DE VENTAS =====");
        foreach (var v in ventas)
        {
            Console.WriteLine(
                $"VentaID: {v.VentaId} | Cliente: {v.Cliente.Nombre} | " +
                $"Medicamento: {v.Medicamento.Nombre} | Cantidad: {v.Cantidad} | Fecha: {v.Fecha}"
            );
        }
    }
}

