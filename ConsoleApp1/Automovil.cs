namespace ConsoleApp1
{
    public class Automovil : Vehiculo
    {
        public string Combustible { get; private set; }

        public Automovil(string marca, string modelo, int anio, string combustible)
            : base(marca, modelo, anio)
        {
            Combustible = combustible;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"   Tipo: Automóvil | Combustible: {Combustible}");
        }
    }
}