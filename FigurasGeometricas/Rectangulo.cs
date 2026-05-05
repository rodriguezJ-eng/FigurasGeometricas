/// <summary>
/// La clase Rectangulo representa un rectángulo en un sistema de figuras geométricas.
/// </summary>
public class Rectangulo : Figura
{
    private double _base;
    private double _altura;
    public Rectangulo(double baseRectangulo, double altura, string color) : base("Rectángulo", color)
    {
        Base = baseRectangulo;
        Altura = altura;
    }
    public double Base { get => _base; set => _base = value; }
    public double Altura { get => _altura; set => _altura = value; }

    /// <summary>
    /// Valida que la base y la altura del rectángulo sean números positivos,
    /// ya que un rectángulo no puede tener dimensiones negativas o cero.
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    protected override void Validar()
    {
        if (Base <= 0)
        {
            throw new ArgumentException("La base debe ser un número positivo.");
        }
        if (Altura <= 0)
        {
            throw new ArgumentException("La altura debe ser un número positivo.");
        }
    }

    /// <summary>
    /// Calcula el área del rectángulo utilizando la fórmula A = b * h,
    /// donde A es el área, b es la base y h es la altura del rectángulo.
    /// </summary>
    /// <returns>El área del rectángulo, calculada como el producto de su base y altura.</returns>
    protected override double CalcularArea()
    {
        return Base * Altura;
    }

    /// <summary>
    /// Calcula el perímetro del rectángulo utilizando la fórmula P = 2 * (b + h),
    /// donde P es el perímetro, b es la base y h es la altura del rectángulo.
    /// </summary>
    /// <returns>El perímetro del rectángulo, calculado como el doble de la suma de su base y altura.</returns>
    protected override double CalcularPerimetro()
    {
        return 2 * (Base + Altura);
    }
    
}