using System;

namespace ClasesHerencia
{
    public class Vehiculo
    {
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public int Anio { get; private set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        // Método virtual para permitir sobreescritura (Punto 1)
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Marca: {Marca} | Modelo: {Modelo} | Año: {Anio}");
        }
    }
}