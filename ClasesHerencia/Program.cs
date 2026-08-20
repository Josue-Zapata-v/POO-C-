using System;

class Vehiculo
{
    // Propiedades privadas
    private string Marca { get; set; }
    private string Modelo { get; set; }
    private int Año { get; set; }

    // Constructor de Vehiculo
    public Vehiculo(string marca, string modelo, int año)
    {
        Marca = marca;
        Modelo = modelo;
        Año = año;
    }
}

class Automovil : Vehiculo
{
    // Propiedad adicional
    private string Combustible { get; set; }

    // Constructor de Automovil
    public Automovil(string marca, string modelo, int año, string combustible)
        : base(marca, modelo, año)
    {
        Combustible = combustible;
    }
}

class Camion : Vehiculo
{
    // Propiedad adicional
    private double CapacidadCarga { get; set; }

    // Constructor de Camion
    public Camion(string marca, string modelo, int año, double capacidadCarga)
        : base(marca, modelo, año)
    {
        CapacidadCarga = capacidadCarga;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Automovil auto1 = new Automovil(
            "Toyota",
            "Corolla",
            2024,
            "Gasolina"
        );

        Camion camion1 = new Camion(
            "Volvo",
            "FH16",
            2023,
            25.5
        );

        Console.WriteLine("Los objetos fueron creados correctamente.");
    }
}