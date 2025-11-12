using System;
using System.Collections.Generic;

class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Motivo { get; set; }
    public int Prioridad { get; set; }
}

class Clinica
{
    private Dictionary<int, Queue<Paciente>> colas;
    private List<Paciente> atendidos;
    private int siguienteId = 1;

    public Clinica()
    {
        colas = new Dictionary<int, Queue<Paciente>>()
        {
            {1, new Queue<Paciente>()},
            {2, new Queue<Paciente>()},
            {3, new Queue<Paciente>()}
        };
        atendidos = new List<Paciente>();
    }

    public void Registrar()
    {
        Console.Write("Nombre del paciente: ");
        string nombre = LeerTexto();

        Console.Write("Edad: ");
        int edad = LeerEntero(1);

        Console.Write("Motivo: ");
        string motivo = LeerTexto();

        int prioridad;
        while (true)
        {
            Console.Write("Prioridad (1-3): ");
            prioridad = LeerEntero();
            if (prioridad >= 1 && prioridad <= 3) break;
            Console.WriteLine("Prioridad inválida. Debe ser 1, 2 o 3.");
        }

        Paciente p = new Paciente
        {
            Id = siguienteId++,
            Nombre = nombre,
            Edad = edad,
            Motivo = motivo,
            Prioridad = prioridad
        };

        colas[prioridad].Enqueue(p);
        Console.WriteLine($"Paciente {nombre} registrado con prioridad {prioridad} (ID {p.Id}).");
    }

    public void Listar()
    {
        Console.WriteLine("\nCola actual (prioridad 1 → 2 → 3):");
        foreach (var prioridad in new int[] { 1, 2, 3 })
        {
            foreach (var pac in colas[prioridad])
            {
                Console.WriteLine($"ID {pac.Id} - {pac.Nombre} (P{prioridad})");
            }
        }
        Console.WriteLine();
    }

    public void Atender()
    {
        foreach (var prioridad in new int[] { 1, 2, 3 })
        {
            if (colas[prioridad].Count > 0)
            {
                var pac = colas[prioridad].Dequeue();
                atendidos.Add(pac);
                Console.WriteLine($"Atendido: {pac.Nombre} (P{prioridad})");
                return;
            }
        }
        Console.WriteLine("No hay pacientes en cola.");
    }

    public void Resumen()
    {
        int total = atendidos.Count;
        int p1 = atendidos.FindAll(p => p.Prioridad == 1).Count;
        int p2 = atendidos.FindAll(p => p.Prioridad == 2).Count;
        int p3 = atendidos.FindAll(p => p.Prioridad == 3).Count;

        Console.WriteLine($"Resumen: Total atendidos: {total} | P1: {p1}, P2: {p2}, P3: {p3}");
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

    private int LeerEntero(int minVal = 0)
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
            Console.WriteLine("Ingrese un número entero válido.");
        }
    }
}

class Program
{
    static void Main()
    {
        Clinica c = new Clinica();
        while (true)
        {
            Console.WriteLine("\n--- Clínica SaludPlus ---");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Listar cola");
            Console.WriteLine("3. Atender siguiente");
            Console.WriteLine("4. Resumen");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione opción: ");

            string opt = Console.ReadLine()?.Trim() ?? "";
            switch (opt)
            {
                case "1": c.Registrar(); break;
                case "2": c.Listar(); break;
                case "3": c.Atender(); break;
                case "4": c.Resumen(); break;
                case "5": Console.WriteLine("Saliendo..."); return;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }
    }
}
