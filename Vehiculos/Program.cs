


using System;

class Vehiculos
{
    static void Main(string[] args)
    {
        // Instanciar 2 Carros
        Carro carro1 = new Carro("Toyota", "Corolla", 2021, 4, "Gasolina");
        Carro carro2 = new Carro("Tesla", "Model 3", 2023, 4, "Eléctrico");

        // Instanciar 2 Motos
        Moto moto1 = new Moto("Honda", "CBR250R", 2022, 250, false);
        Moto moto2 = new Moto("Yamaha", "FZ25", 2020, 250, true);

        // Mostrar información de los vehículos
        Console.WriteLine("Información de los Carros:");
        carro1.MostrarInformacion();
        carro2.MostrarInformacion();

        Console.WriteLine("Información de las Motos:");
        moto1.MostrarInformacion();
        moto2.MostrarInformacion();

        // Para que la consola no se cierre inmediatamente (opcional)
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}

