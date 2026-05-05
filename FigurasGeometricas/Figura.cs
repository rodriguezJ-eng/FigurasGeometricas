using System.Threading.Channels;
/// <summary>
/// Clase abstracta Figura representa una figura geométrica en un sistema de figuras geométricas.
/// </summary>
public abstract class Figura
{
    private string _nombre;
    private string _color;

    /// <summary>
    /// Inicializa el nombre y el color de la figura.
    /// </summary>
    /// <param name="nombre">El nombre de la figura.</param>
    /// <param name="color">El color de la figura.</param>
    protected Figura(string nombre, string color)
    {
        Nombre = nombre;
        Color = color;
    }

    public string Nombre { get => _nombre; protected set => _nombre = value; }
    public string Color { get => _color; set => _color = value; }

    /// <summary>
    /// Método abstracto para validar las dimensiones.
    /// Debe ser implementado obligatoriamente por las clases de cada figura.
    /// </summary>
    protected abstract void Validar();

    /// <summary>
    /// Método abstracto para calcular el área de la figura.
    /// </summary>
    /// <returns></returns>
    protected abstract double CalcularArea();

    /// <summary>
    /// Método abstracto para calcular el perímetro de la figura.
    /// </summary>
    /// <returns></returns>
    protected abstract double CalcularPerimetro();

    /// <summary>
    /// Método que define el proceso de cálculo estructurado en pasos:
    /// Valida las dimensiones, calcula el área y el perímetro, y muestra los resultados.
    /// </summary>
    public void Calcular()
    {
        Validar();
        double area = CalcularArea();
        double perimetro = CalcularPerimetro();

        MostrarResultados(area,perimetro);
    }

    /// <summary>
    /// Método virtual que permite a las clases derivadas proporcionar detalles
    /// agregar información adicional sobre la figura en especifico
    /// por defecto devuelve una cadena vacía si no se sobrescribe en la clase derivada
    /// </summary>
    /// <returns>Texto con detalles adicionales sobre la figura.</returns>
    protected virtual string DetallesExtras() => "";

    /// <summary>
    /// Muestra en consola los resultados del cálculo del área y el perimetro y detalles adicionales
    /// si existen, formateados de manera clara y estructurada para facilitar su lectura.
    /// </summary>
    /// <param name="area">El área calculada de la figura.</param>
    /// <param name="perimetro">El perímetro calculado de la figura.</param>
    private void MostrarResultados(double area, double perimetro)
    {
        Console.WriteLine(new string('-', 40));
        Console.WriteLine($"Figura: {Nombre}");
        Console.WriteLine($"Color: {Color}");
        Console.WriteLine($"Área: {area} u^2");
        Console.WriteLine($"Perímetro: {perimetro}");

        string masDetalles = DetallesExtras();
        if (!string.IsNullOrEmpty(masDetalles))
        {
            Console.WriteLine(masDetalles);
        }
         Console.WriteLine(new string('-', 40));
    }
}