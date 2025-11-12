

using System.Diagnostics;

abstract class Contenido
{
    public string Nombre { get; set; }


    double consumoBitrate;
    private object nombre;

    public double ConsumoBitrate
    {
        get => consumoBitrate;
        set => consumoBitrate = value < 00 ? 00 : value;
    }
    protected Contenido(string nombre, double consumoBitrate)
    {
        nombre= nombre ?? string.Empty;
        consumoBitrate = consumoBitrate;
    }

    public override string ToString() =>
        $"{GetType().Name} | Nombre: {nombre} | Consumo: {ConsumoBitrate:00 kbps}";
}


internal abstract class ContenidoVisual : Pelicula
{
    double capacidad;
    public double Capacidad
    {
        get => capacidad;
        set => capacidad = value < 00 ? 00 : value;
    }

    protected ContenidoVisual(string nombre, double componenteVisual, double capacidad)
        : base(nombre, componenteVisual) => Capacidad = capacidad;

    public override string ToString() => $"{base.ToString()} | Capacidad: {Capacidad:0.##}";


}


abstract class ContendioAuditivo : Cancion
{
    double nombre;
    private double nombreCanion;
    private readonly double nombreCancion;

    public double Nombre
    {
        get => nombreCancion;
        set => nombreCanion = nombreCancion;
      
    }
    public double Cancion { get; }

    protected ContendioAuditivo(string nombre, double consumoBitrate, double peajeAnual)
        : base(nombre, consumoBitrate)
    {
        Cancion = nombreCancion;
    }

   

    public override string ToString() => $"{base.ToString()} | PeajeAnual: {Cancion:0.00}€";
}


internal class Cancion : ContendioAuditivo
{
  
    public double FactorDesgaste => 1.2;

    public Cancion(string nombre, double cantidadBitrate, double capacidad)
        : base(nombre, cantidadBitrate, capacidad) { }

    


    public override string ToString() =>
        $"{base.ToString()} | FactorDesgaste: {FactorDesgaste:0.00} | CostePorKm: {CalcularCostoPorKm():0.000000}€";
}


internal class Pelicula : ContenidoVisual
{
    public Pelicula(string nombre, double duracion)
        : base(nombre, duracion  ) { }

    public object Nombre { get; private set; }

    public override string ToString() =>
        $"{base.ToString()} | Nombre: {Nombre} | Duracion: {duracion():0.000000}€";

    private object duracion()
    {
        throw new NotImplementedException();
    }

    private string GetDebuggerDisplay()
    {
        return this.ToString();
    }
}


class Program
{
    static void Main()
    {
        var flota = new List<Contenido>();
        

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== CATALOGO ===");
            Console.WriteLine("1) Ver catalogo");
            Console.WriteLine("2) Reproducir un contenido del catalogo");
            Console.WriteLine("3) Salir");
            Console.Write("Elige (1-3): ");
            var opcion = Console.ReadLine()?.Trim();

            switch (opcion)
            {
                case "1": VerCatalogo(flota); break;
                case "2": double v = ReproducirContenido(flota); break;
                case "3": Console.WriteLine("Saliendo. ¡Hasta pronto!"); return;

                default: Console.WriteLine("Opción no válida."); break;
            }
        }
    }


    

    private static void VerCatalogo(List<Contenido> flota)
    {
        Console.WriteLine();
        if (!flota.Any())
        {
            Console.WriteLine("No hay catalogo.");
            return;
        }

        flota
            .Select(v => $"{v}")
            .ToList()
            .ForEach(Console.WriteLine);
    }

   
    static double ReproducirContenido(string prompt)
    {
        Console.Write(prompt);
        var raw = Console.ReadLine();
        if (double.TryParse(raw, out double valor)) return valor;
        Console.WriteLine("Contendio no encontrado");
        return 0.0;
    }
}
