using System;
using System.Collections.Generic;

namespace ClasesHerencia
{
    public class Flota
    {
        private List<Vehiculo> vehiculos;

        public Flota()
        {
            vehiculos = new List<Vehiculo>();
        }

        public void AgregarVehiculo(Vehiculo vehiculo)
        {
            vehiculos.Add(vehiculo);
        }

        // Recorre la lista invocando el método polimórfico (Punto 3)
        public void MostrarFlota()
        {
            foreach (var vehiculo in vehiculos)
            {
                vehiculo.MostrarInformacion();
                Console.WriteLine("-----------------------");
            }
        }
    }
}