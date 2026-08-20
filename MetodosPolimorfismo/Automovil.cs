using System;

namespace ClasesHerencia
{
    public class Automovil : Vehiculo
    {
        public string Combustible { get; private set; }

        public Automovil(string marca, string modelo, int anio, string combustible)
            : base(marca, modelo, anio)
        {
            Combustible = combustible;
        }

        // Sobreescritura del método para agregar el combustible (Punto 2)
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Combustible: {Combustible}");
        }
    }
}