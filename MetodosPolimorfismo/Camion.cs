using System;

namespace ClasesHerencia
{
    public class Camion : Vehiculo
    {
        public double CapacidadCarga { get; private set; }

        public Camion(string marca, string modelo, int anio, double capacidadCarga)
            : base(marca, modelo, anio)
        {
            CapacidadCarga = capacidadCarga;
        }

        // Sobreescritura del método para agregar la capacidad de carga (Punto 2)
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Capacidad de Carga: {CapacidadCarga} toneladas");
        }
    }
}