public class Rectangulo : Figure
{
    public double BaseR { get; set; }
    public double Altura { get; set; }

    public Rectangulo(string nombre, double baseR, double altura) : base(nombre)
    {
        BaseR = baseR;
        Altura = altura;
    }

    public override double CalcularArea() => BaseR * Altura;
    public override double CalcularPerimetro() => 2 * (BaseR + Altura);
}
