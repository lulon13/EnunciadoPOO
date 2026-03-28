using System;

public class Program
{
    static Random random = new Random();

    static void MostrarMenu()
    {
        Console.WriteLine("╔══════════════════════════════╗");
        Console.WriteLine("║    TALLER MECÁNICO EXPRESS   ║");
        Console.WriteLine("╠══════════════════════════════╣");
        Console.WriteLine("║ 1. Recibir vehículo          ║");
        Console.WriteLine("║ 2. Entregar vehículo         ║");
        Console.WriteLine("║ 3. Ver historial de vehículos║");
        Console.WriteLine("║ 4. Salir                     ║");
        Console.WriteLine("╚══════════════════════════════╝");
        Console.Write("Elige una opcion: ");
    }

    static void VerVehiculo(Vehiculo vehiculo)
    {
        Console.WriteLine($"  Fabricante:       {vehiculo.GetFabricante()}");
        Console.WriteLine($"  Version:          {vehiculo.GetVersion()}");
        Console.WriteLine($"  Potencia motor:   {vehiculo.GetPropulsor().GetCaballosFuerza()} HP");
        Console.WriteLine($"  Nivel de aceite:  {vehiculo.GetPropulsor().GetNivelAceite()}");
        Console.WriteLine($"  Total reparac.:   {vehiculo.GetCostoReparaciones():F2} pesos");
    }

    static void Main(string[] args)
    {
        Taller   taller    = new Taller();
        Vehiculo vehiculo1 = new Vehiculo("Toyota", "Corolla");
        Vehiculo vehiculo2 = new Vehiculo("Ford", "Focus");
        Vehiculo[] vehiculos = { vehiculo1, vehiculo2 };

        Console.WriteLine("\nBienvenido al sistema del Taller Mecánico Express");
        Console.WriteLine($"Vehículos registrados: {vehiculo1.GetFabricante()} {vehiculo1.GetVersion()} y {vehiculo2.GetFabricante()} {vehiculo2.GetVersion()}\n");

        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string opcion = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (opcion)
            {
                case "1":
                    if (taller.EstaEnUso())
                    {
                        Console.WriteLine("El taller ya está ocupado. Entrega el vehículo actual primero.\n");
                        break;
                    }

                    Console.WriteLine("¿Qué vehículo quieres ingresar al taller?");
                    for (int i = 0; i < vehiculos.Length; i++)
                        Console.WriteLine($"  {i + 1}. {vehiculos[i].GetFabricante()} {vehiculos[i].GetVersion()}");
                    Console.Write("Elige (1-2): ");
                    string eleccion = Console.ReadLine() ?? "";

                    if (eleccion != "1" && eleccion != "2")
                    {
                        Console.WriteLine("Opcion no valida.\n");
                        break;
                    }

                    Vehiculo vehiculoElegido = vehiculos[int.Parse(eleccion) - 1];

                    Console.Write("Tipo de falla: ");
                    string falla = Console.ReadLine() ?? "desconocida";

                    double importe = Math.Round(random.NextDouble() * 500, 2);
                    taller.RecibirVehiculo(vehiculoElegido, falla);
                    vehiculoElegido.RegistrarCosto(importe);

                    Console.WriteLine($"\nVehículo recibido. Falla: \"{falla}\" | Importe: {importe}€");

                    if (falla.ToLower() == "aceite")
                    {
                        int nivelActual = vehiculoElegido.GetPropulsor().GetNivelAceite();
                        vehiculoElegido.GetPropulsor().SetNivelAceite(nivelActual + 10);
                        Console.WriteLine($"Se han añadido 10 litros de aceite. Total: {vehiculoElegido.GetPropulsor().GetNivelAceite()}");
                    }
                    Console.WriteLine();
                    break;

                case "2":
                    if (!taller.EstaEnUso())
                    {
                        Console.WriteLine("El taller está libre, no hay vehículo que entregar.\n");
                        break;
                    }

                    Vehiculo vehiculoEnTaller = taller.GetVehiculo()!;
                    Console.WriteLine($"Entregando {vehiculoEnTaller.GetFabricante()} {vehiculoEnTaller.GetVersion()}...");
                    taller.EntregarVehiculo();
                    Console.WriteLine("Vehículo entregado. El taller está libre.\n");
                    break;

                case "3":
                    Console.WriteLine("=== HISTORIAL DE VEHÍCULOS ===\n");
                    foreach (Vehiculo v in vehiculos)
                    {
                        Console.WriteLine($"--- {v.GetFabricante()} {v.GetVersion()} ---");
                        VerVehiculo(v);
                        Console.WriteLine();
                    }
                    Console.WriteLine($"Total vehículos atendidos por el taller: {taller.GetUnidadesAtendidas()}\n");
                    break;

                case "4":
                    salir = true;
                    Console.WriteLine("=== RESUMEN FINAL ===\n");
                    foreach (Vehiculo v in vehiculos)
                    {
                        Console.WriteLine($"--- {v.GetFabricante()} {v.GetVersion()} ---");
                        VerVehiculo(v);
                        Console.WriteLine();
                    }
                    Console.WriteLine($"Total vehículos atendidos: {taller.GetUnidadesAtendidas()}");
                    Console.WriteLine("Hasta luego.\n");
                    break;

                default:
                    Console.WriteLine("Opcion no valida. Elige entre 1 y 4.\n");
                    break;
            }
        }
    }
}
