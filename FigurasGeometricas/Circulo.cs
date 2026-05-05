/// <summary>
/// Clase Circulo representa un círculo en un sistema de figuras geométricas.
/// </summary>
public class Circulo : Figura
{
    private double _radio;

    public Circulo(double radio, string color) : base("Círculo", color)
    {
        Radio = radio;
    }

    public double Radio { get => _radio; set => _radio = value; }

    /// <summary>
    /// Valida que el radio del círculo sea un número positivo, ya que un círculo no puede tener un radio negativo o cero.
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    protected override void Validar()
    {
        if (Radio <= 0)
        {
            throw new ArgumentException("El radio debe ser un número positivo.");
        }
    }

    /// <summary>
    /// Calcula el área del círculo utilizando la fórmula A = π * r^2, 
    /// donde A es el área, π es una constante matemática (aproximadamente 3.14159) 
    /// y r es el radio del círculo.
    /// </summary>
    /// <returns>El área del círculo.</returns>
    protected override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }

    /// <summary>
    /// Calcula el perímetro del círculo utilizando la fórmula P = 2 * π * r,
    /// donde P es el perímetro, π es una constante matemática (aproximadamente 3.14159)
    /// y r es el radio del círculo.
    /// </summary>
    /// <returns>El perímetro del círculo.</returns>
    protected override double CalcularPerimetro()
    {
        return 2 * Math.PI * Radio;
    }
}