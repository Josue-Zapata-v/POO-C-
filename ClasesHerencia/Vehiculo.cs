namespace ClasesHerencia
{
    public class Vehiculo
    {
        // Propiedades privadas / encapsuladas
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public int Anio { get; private set; }

        // Constructor que inicializa todas las propiedades
        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }
    }
}