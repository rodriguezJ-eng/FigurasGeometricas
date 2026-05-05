/// <summary>
/// La clase Triangulo representa un triángulo en un sistema de figuras geométricas.
/// </summary>
public class Triangulo : Figura
{
    private double _ladoA;
    private double _ladoB;
    private double _ladoC;

    public Triangulo(double A,double B,double C, string color) : base("Triángulo", color)
    {
        LadoA = A;
        LadoB = B;
        LadoC = C;
    }

    public double LadoA { get => _ladoA; set => _ladoA = value; }
    public double LadoB { get => _ladoB; set => _ladoB = value; }
    public double LadoC { get => _ladoC; set => _ladoC = value; }

    /// <summary>
    /// Valida que los lados del triángulo sean números positivos 
    /// y que cumplan la desigualdad triangular, 
    /// que establece que la suma de las longitudes de dos lados cualesquiera de un triángulo 
    /// debe ser mayor que la longitud del tercer lado.
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    protected override void Validar()
    {
        if (LadoA <= 0 || LadoB <= 0 || LadoC <= 0)
        {
            throw new ArgumentException("Los lados deben ser números positivos.");
        }

        if (LadoA + LadoB <= LadoC || LadoA + LadoC <= LadoB || LadoB + LadoC <= LadoA)
        {
            throw new ArgumentException("La suma de dos lados cualesquiera debe ser mayor que el tercer lado.");
        }
    }

    /// <summary>
    /// Calcula el área del triángulo utilizando la fórmula de Herón, 
    /// que es una fórmula matemática que permite calcular el área de un triángulo a partir de las longitudes de sus tres lados.
    /// La fórmula se basa en el semiperímetro del triángulo, que es la mitad de la suma de sus lados.
    /// </summary>
    /// <returns>El área del triángulo.</returns>
    protected override double CalcularArea()
    {
        double semiPerimetro = (LadoA + LadoB + LadoC) / 2;
        return Math.Sqrt(semiPerimetro * (semiPerimetro - LadoA) * (semiPerimetro - LadoB) * (semiPerimetro - LadoC));
    }

    /// <summary>
    /// Calcula el perímetro del triángulo sumando las longitudes de sus tres lados.
    /// </summary>
    /// <returns>El perímetro del triángulo.</returns>
    protected override double CalcularPerimetro()
    {
        return LadoA + LadoB + LadoC;
    }

    /// <summary>
    /// Determina el tipo de triángulo según la igualdad de sus lados:
    /// Equilátero: todos los lados son iguales.
    /// Isósceles: dos lados son iguales.
    /// Escaleno: todos los lados son diferentes.
    /// </summary>
    /// <returns>Una cadena que indica el tipo de triángulo.</returns>
    protected override string DetallesExtras()
    {
        if (LadoA == LadoB && LadoB == LadoC) return "Tipo: Equilátero";
        if (LadoA == LadoB || LadoA == LadoC || LadoB == LadoC) return "Tipo: Isósceles";
        return "Tipo: Escaleno";
    }
}