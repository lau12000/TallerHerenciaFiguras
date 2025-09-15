public class Triangulo : Figure
{
    public double LadoA { get; set; }
    public double BaseT { get; set; }
    public double LadoC { get; set; }
    public double Altura { get; set; }

    public Triangulo(string nombre, double baseT, double altura, double ladoA, double ladoC) : base(nombre)
    {
        BaseT = baseT;
        Altura = altura;
        LadoA = ladoA;
        LadoC = ladoC;
    }

    public override double CalcularArea() => (BaseT * Altura) / 2;
    public override double CalcularPerimetro() => LadoA + BaseT + LadoC;
}
