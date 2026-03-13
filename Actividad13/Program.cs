// Un laboratorio de informática desea desarrollar un programa en C#
// que permita registrar el rendimiento de varios dispositivos tecnológicos durante pruebas de funcionamiento.

using System; using System.Collections.Generic;


List<Dispositivo> dispositivos = new List<Dispositivo>();

Console.WriteLine("Ingrese el número de dispositivos que desea registrar:");
int numeroDispositivos = int.Parse(Console.ReadLine());

for (int i = 0; i < numeroDispositivos; i++)
{
    Dispositivo dispositivo = new Dispositivo();

    Console.WriteLine($"Ingrese el nombre del dispositivo {i + 1}:"); dispositivo.Nombre = Console.ReadLine();
    Console.WriteLine($"Rendimiento preuba 1 del dispositivo {i + 1}:"); dispositivo.Rendimiento1 = double.Parse(Console.ReadLine());
    Console.WriteLine($"Rendimiento prueba 2 del dispositivo {i + 1}:"); dispositivo.Rendimiento2 = double.Parse(Console.ReadLine());
    Console.WriteLine($"Rendimiento preuba 3 del dispositivo {i + 1}:"); dispositivo.Rendimiento3 = double.Parse(Console.ReadLine());

    dispositivos.Add(dispositivo);
}

    Console.WriteLine("\n| Listado de dispositivos registrados |\n");
    foreach (var item in dispositivos)
    {
        item.MostrarInformacion();
        item.PromedioRendimiento();
    }

class Dispositivo
{
    public string Nombre;
    public double Rendimiento1;
    public double Rendimiento2;
    public double Rendimiento3;

    public double PromedioRendimiento()
    {
        return (Rendimiento1 + Rendimiento2 + Rendimiento3) / 3;
    }   

    public string Estado()
    {
        double promedio = PromedioRendimiento();
        if (promedio >= 80)
            return "Optimo";
        else if (promedio <80)
            return "Necesita Mantenimiento";
        else
            return "Regular";
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Dispositivo: {Nombre}");
        Console.WriteLine($"Rendimiento Prueba 1: {Rendimiento1}");
        Console.WriteLine($"Rendimiento Prueba 2: {Rendimiento2}");
        Console.WriteLine($"Rendimiento Prueba 3: {Rendimiento3}");
        Console.WriteLine($"Promedio de Rendimiento: {PromedioRendimiento()}");
        Console.WriteLine($"Estado: {Estado()}");
    }

}
