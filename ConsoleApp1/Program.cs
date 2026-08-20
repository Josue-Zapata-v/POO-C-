using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instancias iniciales y prueba de Flota (Punto 10)
            Automovil auto1 = new Automovil("Toyota", "Corolla", 2022, "Gasolina");
            Camion camion1 = new Camion("Volvo", "FH16", 2020, 25.5);

            Flota miFlota = new Flota();
            miFlota.AgregarVehiculo(auto1);
            miFlota.AgregarVehiculo(camion1);

            // Lista general para el menú (Puntos 11 y 12)
            List<Vehiculo> vehiculos = new List<Vehiculo>
            {
                auto1,
                camion1,
                new Automovil("Tesla", "Model 3", 2023, "Eléctrico")
            };

            // Menú interactivo (Puntos 13, 14 y 15)
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n===== MENÚ DE OPCIONES =====");
                Console.WriteLine("1. Mostrar información de vehículos");
                Console.WriteLine("2. Calcular costo de viaje");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        miFlota.MostrarFlota();
                        break;

                    case "2":
                        CalcularCostoViaje(vehiculos);
                        break;

                    case "3":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }

        static void CalcularCostoViaje(List<Vehiculo> lista)
        {
            Console.WriteLine("\n--- CALCULAR COSTO DE VIAJE ---");
            Console.WriteLine("Seleccione un vehículo:");

            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {lista[i].Marca} {lista[i].Modelo}");
            }

            Console.Write("Número de vehículo: ");
            if (int.TryParse(Console.ReadLine(), out int seleccion) && seleccion > 0 && seleccion <= lista.Count)
            {
                Vehiculo vehiculoSeleccionado = lista[seleccion - 1];

                Console.Write("Ingrese la distancia del viaje (en km): ");
                if (double.TryParse(Console.ReadLine(), out double distancia))
                {
                    double costo = distancia * 0.5; // Tarifa base ejemplo ($0.5 por km)
                    Console.WriteLine($"\nEl costo estimado del viaje de {distancia} km para el vehículo {vehiculoSeleccionado.Marca} {vehiculoSeleccionado.Modelo} es: ${costo:F2}");
                }
                else
                {
                    Console.WriteLine("Distancia no válida.");
                }
            }
            else
            {
                Console.WriteLine("Selección inválida.");
            }
        }
    }
}