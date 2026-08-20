namespace ClasesHerencia
{
    public class Automovil : Vehiculo
    {
        // Propiedad adicional de la clase derivada
        public string Combustible { get; private set; }

        // Constructor que recibe todo e inicializa la base con base()
        public Automovil(string marca, string modelo, int anio, string combustible)
            : base(marca, modelo, anio)
        {
            Combustible = combustible;
        }
    }
}