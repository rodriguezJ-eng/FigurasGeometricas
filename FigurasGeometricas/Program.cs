Console.WriteLine("=== ========= PRUEBAS DE FIGURAS ================\n");
Figura[] figuras = new Figura[]
{
    new Circulo(5, "Rojo"),
    new Rectangulo(4, 6, "Azul"),
    new Triangulo(3, 4, 5, "Verde"),    // Escaleno
    new Triangulo(5, 5, 5, "Amarillo"), // Equilátero
    new Triangulo(5, 5, 3, "Morado")    // Isósceles
};

foreach (var figura in figuras)
{
    try
    {
        figura.Calcular();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en {figura.Nombre}: {ex.Message}");
    }
}

Console.WriteLine("\n============= PRUEBAS CON ERRORES ===============\n");

Figura[] errores = new Figura[]
{
            new Circulo(-2, "Negro"),
            new Rectangulo(0, 5, "Gris"),
            new Rectangulo(4, -3, "Gris"),
            new Triangulo(1, 2, 10, "Naranja")
};

foreach (var figura in errores)
{
    try
    {
        figura.Calcular();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error esperado en {figura.Nombre}: {ex.Message}");
    }
}