using System;
using System.Collections.Generic;
using System.Linq;

class Producto
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public double Precio { get; set; }
    public int Stock { get; set; }
}

class Inventario
{
    private Dictionary<string, Producto> items = new();

    public void Agregar()
    {
        Console.Write("Código (único): ");
        string codigo = LeerTexto();
        if (items.ContainsKey(codigo))
        {
            Console.WriteLine("Código ya existe.");
            return;
        }

        Console.Write("Nombre: ");
        string nombre = LeerTexto();

        Console.Write("Precio: ");
        double precio = LeerDouble(0);

        Console.Write("Stock: ");
        int stock = LeerEntero(0);

        items[codigo] = new Producto { Codigo = codigo, Nombre = nombre, Precio = precio, Stock = stock };
        Console.WriteLine($"Producto {nombre} agregado con código {codigo}.");
    }

    public void Ajustar()
    {
        Console.Write("Código del producto a ajustar: ");
        string codigo = LeerTexto();
        if (!items.ContainsKey(codigo))
        {
            Console.WriteLine("No existe ese código.");
            return;
        }

        Console.Write("Delta de stock (puede ser negativo): ");
        int delta = LeerEntero(int.MinValue);
        int nuevo = items[codigo].Stock + delta;
        if (nuevo < 0)
        {
            Console.WriteLine("Ajuste inválido: stock final sería negativo.");
            return;
        }

        items[codigo].Stock = nuevo;
        Console.WriteLine($"Stock actualizado. Código {codigo} -> stock {nuevo}.");
    }

    public void Eliminar()
    {
        Console.Write("Código a eliminar: ");
        string codigo = LeerTexto();
        if (!items.ContainsKey(codigo))
        {
            Console.WriteLine("No existe ese código.");
            return;
        }

        Console.Write($"Confirma eliminar {items[codigo].Nombre} (s/n)? ");
        string resp = Console.ReadLine()?.Trim().ToLower();
        if (resp == "s")
        {
            items.Remove(codigo);
            Console.WriteLine("Eliminado.");
        }
        else
        {
            Console.WriteLine("Cancelado.");
        }
    }

    public void Listar()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Inventario vacío.");
            return;
        }

        Console.WriteLine("Código | Nombre | Precio | Stock");
        foreach (var p in items.Values)
        {
            Console.WriteLine($"{p.Codigo} | {p.Nombre} | {p.Precio} | {p.Stock}");
        }
    }

    public void Buscar()
    {
        Console.Write("Ingrese criterio de búsqueda por nombre (parcial): ");
        string criterio = Console.ReadLine()?.Trim().ToLower() ?? "";
        if (criterio == "")
        {
            Console.WriteLine("Criterio vacío.");
            return;
        }

        var encontrados = items.Values
            .Where(p => p.Nombre.ToLower().Contains(criterio))
            .ToList();

        if (encontrados.Count == 0)
        {
            Console.WriteLine("No hay coincidencias.");
            return;
        }

        Console.WriteLine("Resultados:");
        foreach (var p in encontrados)
        {
            Console.WriteLine($"{p.Codigo} | {p.Nombre} | {p.Precio} | {p.Stock}");
        }
    }

    private string LeerTexto()
    {
        while (true)
        {
            string t = Console.ReadLine()?.Trim() ?? "";
            if (t == "") Console.WriteLine("No puede estar vacío.");
            else return t;
        }
    }

    private int LeerEntero(int minVal)
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int v))
            {
                if (v < minVal)
                {
                    Console.WriteLine($"Debe ser >= {minVal}.");
                    continue;
                }
                return v;
            }
            Console.WriteLine("Ingrese un entero válido.");
        }
    }

    private double LeerDouble(double minVal)
    {
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out double v))
            {
                if (v < minVal)
                {
                    Console.WriteLine($"Debe ser >= {minVal}.");
                    continue;
                }
                return v;
            }
            Console.WriteLine("Ingrese un número válido.");
        }
    }
}

class Program
{
    static void Main()
    {
        Inventario inv = new Inventario();
        while (true)
        {
            Console.WriteLine("\n--- Electromarket ---");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Ajustar stock");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Listar");
            Console.WriteLine("5. Buscar");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione opción: ");

            string opt = Console.ReadLine()?.Trim() ?? "";
            switch (opt)
            {
                case "1": inv.Agregar(); break;
                case "2": inv.Ajustar(); break;
                case "3": inv.Eliminar(); break;
                case "4": inv.Listar(); break;
                case "5": inv.Buscar(); break;
                case "6": Console.WriteLine("Saliendo..."); return;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }
    }
}
