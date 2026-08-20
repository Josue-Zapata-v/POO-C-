using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    public class Flota
    {
        private List<Vehiculo> listaVehiculos;

        public Flota()
        {
            listaVehiculos = new List<Vehiculo>();
        }

        public void AgregarVehiculo(Vehiculo v)
        {
            listaVehiculos.Add(v);
        }

        public void MostrarFlota()
        {
            Console.WriteLine("\n--- MOSTRANDO FLOTA ---");
            foreach (var v in listaVehiculos)
            {
                v.MostrarInformacion();
                Console.WriteLine("-----------------------");
            }
        }
    }
}