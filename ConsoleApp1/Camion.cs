namespace ConsoleApp1
{
    public class Camion : Vehiculo
    {
        public double CapacidadCarga { get; private set; }

        public Camion(string marca, string modelo, int anio, double capacidadCarga)
            : base(marca, modelo, anio)
        {
            CapacidadCarga = capacidadCarga;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"   Tipo: Camión | Capacidad de Carga: {CapacidadCarga} toneladas");
        }
    }
}