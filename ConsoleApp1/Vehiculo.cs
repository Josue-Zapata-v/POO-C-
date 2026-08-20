namespace ConsoleApp1
{
    public class Vehiculo
    {
        // Propiedades privadas con getters/setters
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public int Anio { get; private set; }

        // Constructor
        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        // Método virtual
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Marca: {Marca} | Modelo: {Modelo} | Año: {Anio}");
        }
    }
}